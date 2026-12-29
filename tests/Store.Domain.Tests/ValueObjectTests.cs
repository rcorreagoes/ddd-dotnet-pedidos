using Store.Domain.Common;
using Store.Domain.Orders;

namespace Store.Domain.Tests;

public class ValueObjectTests
{
    [Fact]
    public void Money_is_compared_by_value()
    {
        Assert.Equal(Money.Of(10m, "BRL"), Money.Of(10.00m, "brl"));
    }

    [Fact]
    public void Money_does_not_mix_currencies()
    {
        Assert.Throws<DomainException>(() => Money.Of(10m, "BRL").Add(Money.Of(10m, "USD")));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("REAL")]
    [InlineData("R$1")]
    public void Money_requires_a_three_letter_currency(string? currency)
    {
        Assert.Throws<DomainException>(() => Money.Of(1m, currency));
    }

    [Fact]
    public void Money_cannot_be_negative()
    {
        Assert.Throws<DomainException>(() => Money.Of(-0.01m, "BRL"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Quantity_must_be_positive(int value)
    {
        Assert.Throws<DomainException>(() => Quantity.Of(value));
    }

    [Fact]
    public void Quantity_does_not_overflow()
    {
        Assert.Throws<DomainException>(() => Quantity.Of(int.MaxValue).Add(Quantity.Of(1)));
    }

    [Fact]
    public void Identifiers_cannot_be_empty()
    {
        Assert.Throws<DomainException>(() => ProductId.Of(Guid.Empty));
        Assert.Throws<DomainException>(() => CustomerId.Of(Guid.Empty));
    }
}
