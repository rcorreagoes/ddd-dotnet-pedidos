using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Store.Application.Abstractions;
using Store.Application.Orders;
using Store.Domain.Orders;
using Store.Domain.Orders.Events;

namespace Store.Api.Tests;

public sealed class OrderEndpointsTests : IDisposable
{
    private readonly StoreApiFactory _factory = new();
    private readonly HttpClient _client;

    public OrderEndpointsTests() => _client = _factory.CreateClient();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Order_goes_from_draft_to_shipped()
    {
        var id = await CreateOrderAsync();
        var product = Guid.NewGuid();

        await AddItemAsync(id, product, 200m, 1);
        await AddItemAsync(id, product, 200m, 2);
        await AddItemAsync(id, Guid.NewGuid(), 49.90m, 1);
        await PostAsync($"/orders/{id}/confirm", HttpStatusCode.OK);
        await PostAsync($"/orders/{id}/ship", HttpStatusCode.OK);

        var order = await _client.GetFromJsonAsync<OrderResponse>($"/orders/{id}");
        Assert.Equal("Shipped", order!.Status);
        Assert.Equal(649.90m, order.Total);
        Assert.Equal(3, order.Lines.Single(l => l.ProductId == product).Quantity);
        await PostAsync($"/orders/{id}/cancel", HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Removed_item_is_gone_after_reload()
    {
        var id = await CreateOrderAsync();
        var product = Guid.NewGuid();
        await AddItemAsync(id, product, 10m, 1);

        var response = await _client.DeleteAsync($"/orders/{id}/items/{product}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var order = await _client.GetFromJsonAsync<OrderResponse>($"/orders/{id}");
        Assert.Empty(order!.Lines);
    }

    [Fact]
    public async Task Confirmation_event_is_dispatched_once()
    {
        var id = await CreateOrderAsync();
        await AddItemAsync(id, Guid.NewGuid(), 10m, 1);

        await PostAsync($"/orders/{id}/confirm", HttpStatusCode.OK);
        await PostAsync($"/orders/{id}/confirm", HttpStatusCode.UnprocessableEntity);

        var confirmed = Assert.IsType<OrderConfirmed>(Assert.Single(_factory.Events.Received));
        Assert.Equal(id, confirmed.OrderId.Value);
    }

    [Fact]
    public async Task Broken_rule_returns_422_with_the_reason()
    {
        var id = await CreateOrderAsync();

        var response = await _client.PostAsync($"/orders/{id}/confirm", null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("vazio", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Missing_currency_returns_422()
    {
        var response = await _client.PostAsJsonAsync("/orders", new { customerId = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_order_returns_404()
    {
        var response = await _client.GetAsync($"/orders/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Simultaneous_changes_to_the_same_order_conflict()
    {
        var id = OrderId.Of(await CreateOrderAsync());
        await AddItemAsync(id.Value, Guid.NewGuid(), 10m, 1);

        using var scopeA = _factory.Services.CreateScope();
        using var scopeB = _factory.Services.CreateScope();
        var orderA = await scopeA.ServiceProvider.GetRequiredService<IOrderRepository>().FindAsync(id, default);
        var orderB = await scopeB.ServiceProvider.GetRequiredService<IOrderRepository>().FindAsync(id, default);

        orderA!.Confirm(DateTimeOffset.UtcNow);
        orderB!.AddItem(ProductId.Of(Guid.NewGuid()), Money.Of(5m, "BRL"), Quantity.Of(1));
        await scopeA.ServiceProvider.GetRequiredService<IUnitOfWork>().CommitAsync(default);

        await Assert.ThrowsAsync<ConcurrencyException>(() =>
            scopeB.ServiceProvider.GetRequiredService<IUnitOfWork>().CommitAsync(default));
        var saved = await _client.GetFromJsonAsync<OrderResponse>($"/orders/{id.Value}");
        Assert.Single(saved!.Lines);
    }

    private async Task<Guid> CreateOrderAsync()
    {
        var response = await _client.PostAsJsonAsync("/orders", new { customerId = Guid.NewGuid(), currency = "BRL" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<OrderResponse>())!.Id;
    }

    private async Task AddItemAsync(Guid orderId, Guid productId, decimal unitPrice, int quantity)
    {
        var response = await _client.PostAsJsonAsync(
            $"/orders/{orderId}/items", new { productId, unitPrice, currency = "BRL", quantity });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task PostAsync(string url, HttpStatusCode expected)
    {
        var response = await _client.PostAsync(url, null);
        Assert.Equal(expected, response.StatusCode);
    }
}
