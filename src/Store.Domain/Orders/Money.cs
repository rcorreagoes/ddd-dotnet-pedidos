using Store.Domain.Common;

namespace Store.Domain.Orders;

/// <summary>
/// Objeto de valor: não tem identidade, é imutável e é comparado pelo conteúdo.
/// Se existe um Money, ele é válido.
/// </summary>
public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Of(decimal amount, string? currency)
    {
        if (amount < 0)
            throw new DomainException("O valor não pode ser negativo.");

        if (currency is not { Length: 3 } || !currency.All(char.IsAsciiLetter))
            throw new DomainException("A moeda deve ter três letras, como BRL.");

        return new Money(amount, currency.ToUpperInvariant());
    }

    public static Money Zero(string? currency) => Of(0m, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException($"Não é possível somar {Currency} com {other.Currency}.");

        return new Money(Amount + other.Amount, Currency);
    }

    public Money Multiply(Quantity quantity) => new(Amount * quantity.Value, Currency);
}
