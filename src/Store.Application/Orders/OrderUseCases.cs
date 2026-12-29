using Store.Application.Abstractions;
using Store.Domain.Orders;

namespace Store.Application.Orders;

/// <summary>
/// Casos de uso: carregam o agregado, pedem a operação e gravam.
/// Repare que não há nenhum "if" de regra de negócio aqui.
/// </summary>
public sealed class OrderUseCases(IOrderRepository orders, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<OrderResponse> CreateAsync(Guid customerId, string? currency, CancellationToken ct)
    {
        var order = Order.Create(CustomerId.Of(customerId), currency);
        orders.Add(order);
        await unitOfWork.CommitAsync(ct);
        return OrderResponse.From(order);
    }

    public async Task<OrderResponse> GetAsync(Guid orderId, CancellationToken ct) =>
        OrderResponse.From(await LoadAsync(orderId, ct));

    public Task<OrderResponse> AddItemAsync(
        Guid orderId, Guid productId, decimal unitPrice, string? currency, int quantity, CancellationToken ct) =>
        ChangeAsync(
            orderId,
            order => order.AddItem(ProductId.Of(productId), Money.Of(unitPrice, currency), Quantity.Of(quantity)),
            ct);

    public Task<OrderResponse> RemoveItemAsync(Guid orderId, Guid productId, CancellationToken ct) =>
        ChangeAsync(orderId, order => order.RemoveItem(ProductId.Of(productId)), ct);

    public Task<OrderResponse> ConfirmAsync(Guid orderId, CancellationToken ct) =>
        ChangeAsync(orderId, order => order.Confirm(clock.GetUtcNow()), ct);

    public Task<OrderResponse> ShipAsync(Guid orderId, CancellationToken ct) =>
        ChangeAsync(orderId, order => order.Ship(), ct);

    public Task<OrderResponse> CancelAsync(Guid orderId, CancellationToken ct) =>
        ChangeAsync(orderId, order => order.Cancel(), ct);

    private async Task<OrderResponse> ChangeAsync(Guid orderId, Action<Order> change, CancellationToken ct)
    {
        var order = await LoadAsync(orderId, ct);
        change(order);
        await unitOfWork.CommitAsync(ct);
        return OrderResponse.From(order);
    }

    private async Task<Order> LoadAsync(Guid orderId, CancellationToken ct) =>
        await orders.FindAsync(OrderId.Of(orderId), ct) ?? throw new OrderNotFoundException(orderId);
}
