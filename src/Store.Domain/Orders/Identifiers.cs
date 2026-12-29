using Store.Domain.Common;

namespace Store.Domain.Orders;

// Identificadores tipados: o compilador impede passar um CustomerId onde se espera um ProductId.

public sealed record OrderId
{
    public Guid Value { get; }

    private OrderId(Guid value) => Value = value;

    public static OrderId New() => new(Guid.CreateVersion7());

    public static OrderId Of(Guid value) => new(Identifier.NotEmpty(value, "pedido"));
}

public sealed record CustomerId
{
    public Guid Value { get; }

    private CustomerId(Guid value) => Value = value;

    public static CustomerId Of(Guid value) => new(Identifier.NotEmpty(value, "cliente"));
}

public sealed record ProductId
{
    public Guid Value { get; }

    private ProductId(Guid value) => Value = value;

    public static ProductId Of(Guid value) => new(Identifier.NotEmpty(value, "produto"));
}

file static class Identifier
{
    public static Guid NotEmpty(Guid value, string name) =>
        value == Guid.Empty
            ? throw new DomainException($"O identificador do {name} é obrigatório.")
            : value;
}
