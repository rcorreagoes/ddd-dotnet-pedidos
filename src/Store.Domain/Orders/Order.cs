using Store.Domain.Common;
using Store.Domain.Orders.Events;

namespace Store.Domain.Orders;

/// <summary>
/// Raiz do agregado de pedido. Todas as regras sobre um pedido vivem aqui.
/// Não há setters públicos: o estado só muda por operações com nome do negócio.
/// </summary>
public sealed class Order : AggregateRoot
{
    private readonly List<OrderLine> _lines = [];

    public OrderId Id { get; private set; } = null!;
    public CustomerId CustomerId { get; private set; } = null!;
    public string Currency { get; private set; } = null!;
    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

    public Money Total => _lines.Aggregate(Money.Zero(Currency), (sum, line) => sum.Add(line.Subtotal));

    private Order() { } // usado pelo EF Core

    public static Order Create(CustomerId customerId, string? currency) => new()
    {
        Id = OrderId.New(),
        CustomerId = customerId,
        Currency = Money.Zero(currency).Currency,
        Status = OrderStatus.Draft
    };

    public void AddItem(ProductId productId, Money unitPrice, Quantity quantity)
    {
        EnsureDraft();

        if (unitPrice.Currency != Currency)
            throw new DomainException($"Este pedido só aceita itens em {Currency}.");

        var existing = FindLine(productId);

        if (existing is null)
            _lines.Add(new OrderLine(productId, unitPrice, quantity));
        else if (existing.UnitPrice == unitPrice)
            existing.Increase(quantity);
        else
            throw new DomainException("O produto já está no pedido com outro preço.");

        MarkChanged();
    }

    public void RemoveItem(ProductId productId)
    {
        EnsureDraft();

        var line = FindLine(productId)
            ?? throw new DomainException("O produto não está no pedido.");

        _lines.Remove(line);
        MarkChanged();
    }

    public void Confirm(DateTimeOffset now)
    {
        if (Status != OrderStatus.Draft)
            throw new DomainException("Só um pedido em rascunho pode ser confirmado.");

        if (_lines.Count == 0)
            throw new DomainException("Um pedido vazio não pode ser confirmado.");

        ChangeStatus(OrderStatus.Confirmed);
        Raise(new OrderConfirmed(Id, CustomerId, Total, now));
    }

    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
            throw new DomainException("Só um pedido confirmado pode ser enviado.");

        ChangeStatus(OrderStatus.Shipped);
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Shipped)
            throw new DomainException("Um pedido enviado não pode ser cancelado.");

        if (Status == OrderStatus.Cancelled)
            throw new DomainException("O pedido já está cancelado.");

        ChangeStatus(OrderStatus.Cancelled);
    }

    private OrderLine? FindLine(ProductId productId) =>
        _lines.SingleOrDefault(line => line.ProductId == productId);

    private void EnsureDraft()
    {
        if (Status != OrderStatus.Draft)
            throw new DomainException("Os itens só podem mudar enquanto o pedido é um rascunho.");
    }

    private void ChangeStatus(OrderStatus status)
    {
        Status = status;
        MarkChanged();
    }
}
