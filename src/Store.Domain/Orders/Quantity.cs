using Store.Domain.Common;

namespace Store.Domain.Orders;

/// <summary>Objeto de valor: uma quantidade sempre positiva.</summary>
public sealed record Quantity
{
    public int Value { get; }

    private Quantity(int value) => Value = value;

    public static Quantity Of(int value) =>
        value > 0
            ? new Quantity(value)
            : throw new DomainException("A quantidade deve ser maior que zero.");

    public Quantity Add(Quantity other)
    {
        if (Value > int.MaxValue - other.Value)
            throw new DomainException("A quantidade é grande demais.");

        return new Quantity(Value + other.Value);
    }
}
