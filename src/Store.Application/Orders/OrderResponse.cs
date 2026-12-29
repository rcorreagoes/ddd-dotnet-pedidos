using Store.Domain.Orders;

namespace Store.Application.Orders;

/// <summary>O que sai da aplicação. O agregado nunca é serializado diretamente.</summary>
public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal Total,
    string Currency,
    IReadOnlyList<OrderLineResponse> Lines)
{
    public static OrderResponse From(Order order) => new(
        order.Id.Value,
        order.CustomerId.Value,
        order.Status.ToString(),
        order.Total.Amount,
        order.Currency,
        [.. order.Lines.Select(line => new OrderLineResponse(
            line.ProductId.Value,
            line.UnitPrice.Amount,
            line.Quantity.Value,
            line.Subtotal.Amount))]);
}

public sealed record OrderLineResponse(Guid ProductId, decimal UnitPrice, int Quantity, decimal Subtotal);
