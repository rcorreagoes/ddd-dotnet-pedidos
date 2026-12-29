using Store.Domain.Common;

namespace Store.Domain.Orders.Events;

public sealed record OrderConfirmed(
    OrderId OrderId,
    CustomerId CustomerId,
    Money Total,
    DateTimeOffset OccurredAt) : IDomainEvent;
