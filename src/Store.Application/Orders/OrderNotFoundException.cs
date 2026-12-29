namespace Store.Application.Orders;

public sealed class OrderNotFoundException(Guid orderId)
    : Exception($"O pedido {orderId} não foi encontrado.");
