using Store.Application.Orders;

namespace Store.Api;

public sealed record CreateOrderRequest(Guid CustomerId, string? Currency);

public sealed record AddItemRequest(Guid ProductId, decimal UnitPrice, string? Currency, int Quantity);

public static class OrderEndpoints
{
    public static void MapOrders(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/orders");

        orders.MapPost("/", async (CreateOrderRequest request, OrderUseCases useCases, CancellationToken ct) =>
        {
            var order = await useCases.CreateAsync(request.CustomerId, request.Currency, ct);
            return Results.Created($"/orders/{order.Id}", order);
        });

        orders.MapGet("/{id:guid}", (Guid id, OrderUseCases useCases, CancellationToken ct) =>
            useCases.GetAsync(id, ct));

        orders.MapPost("/{id:guid}/items",
            (Guid id, AddItemRequest request, OrderUseCases useCases, CancellationToken ct) =>
                useCases.AddItemAsync(
                    id, request.ProductId, request.UnitPrice, request.Currency, request.Quantity, ct));

        orders.MapDelete("/{id:guid}/items/{productId:guid}",
            (Guid id, Guid productId, OrderUseCases useCases, CancellationToken ct) =>
                useCases.RemoveItemAsync(id, productId, ct));

        // As rotas usam os verbos do negócio, e não um PUT genérico que troca o status.
        orders.MapPost("/{id:guid}/confirm", (Guid id, OrderUseCases useCases, CancellationToken ct) =>
            useCases.ConfirmAsync(id, ct));

        orders.MapPost("/{id:guid}/ship", (Guid id, OrderUseCases useCases, CancellationToken ct) =>
            useCases.ShipAsync(id, ct));

        orders.MapPost("/{id:guid}/cancel", (Guid id, OrderUseCases useCases, CancellationToken ct) =>
            useCases.CancelAsync(id, ct));
    }
}
