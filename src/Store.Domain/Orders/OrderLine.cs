namespace Store.Domain.Orders;

/// <summary>
/// Entidade interna do agregado, identificada pelo produto dentro do pedido.
/// Os métodos que a alteram são internal: de fora do domínio, só o Order mexe nela.
/// </summary>
public sealed class OrderLine
{
    public ProductId ProductId { get; private set; } = null!;
    public Money UnitPrice { get; private set; } = null!;
    public Quantity Quantity { get; private set; } = null!;

    public Money Subtotal => UnitPrice.Multiply(Quantity);

    private OrderLine() { } // usado pelo EF Core

    internal OrderLine(ProductId productId, Money unitPrice, Quantity quantity)
    {
        ProductId = productId;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal void Increase(Quantity quantity) => Quantity = Quantity.Add(quantity);
}
