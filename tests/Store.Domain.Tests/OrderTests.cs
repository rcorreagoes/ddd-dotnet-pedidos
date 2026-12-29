using Store.Domain.Common;
using Store.Domain.Orders;
using Store.Domain.Orders.Events;

namespace Store.Domain.Tests;

public class OrderTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 29, 12, 0, 0, TimeSpan.Zero);
    private static readonly ProductId Keyboard = ProductId.Of(Guid.NewGuid());
    private static readonly ProductId Mouse = ProductId.Of(Guid.NewGuid());

    private static Order NewOrder() => Order.Create(CustomerId.Of(Guid.NewGuid()), "BRL");

    private static Order OrderWithKeyboard()
    {
        var order = NewOrder();
        order.AddItem(Keyboard, Money.Of(200m, "BRL"), Quantity.Of(1));
        return order;
    }

    private static Order ConfirmedOrder()
    {
        var order = OrderWithKeyboard();
        order.Confirm(Now);
        return order;
    }

    [Fact]
    public void New_order_is_an_empty_draft()
    {
        var order = NewOrder();

        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Empty(order.Lines);
        Assert.Equal(Money.Of(0m, "BRL"), order.Total);
    }

    [Fact]
    public void Total_sums_all_lines()
    {
        var order = OrderWithKeyboard();
        order.AddItem(Mouse, Money.Of(49.90m, "BRL"), Quantity.Of(2));

        Assert.Equal(Money.Of(299.80m, "BRL"), order.Total);
    }

    [Fact]
    public void Adding_the_same_product_increases_its_quantity()
    {
        var order = OrderWithKeyboard();
        order.AddItem(Keyboard, Money.Of(200m, "BRL"), Quantity.Of(2));

        var line = Assert.Single(order.Lines);
        Assert.Equal(Quantity.Of(3), line.Quantity);
    }

    [Fact]
    public void Same_product_with_another_price_is_rejected()
    {
        Assert.Throws<DomainException>(() =>
            OrderWithKeyboard().AddItem(Keyboard, Money.Of(150m, "BRL"), Quantity.Of(1)));
    }

    [Fact]
    public void Item_in_another_currency_is_rejected()
    {
        Assert.Throws<DomainException>(() =>
            NewOrder().AddItem(Mouse, Money.Of(10m, "USD"), Quantity.Of(1)));
    }

    [Fact]
    public void Item_can_be_removed_from_a_draft()
    {
        var order = OrderWithKeyboard();
        order.RemoveItem(Keyboard);

        Assert.Empty(order.Lines);
    }

    [Fact]
    public void Removing_an_unknown_product_is_rejected()
    {
        Assert.Throws<DomainException>(() => OrderWithKeyboard().RemoveItem(Mouse));
    }

    [Fact]
    public void Empty_order_cannot_be_confirmed()
    {
        Assert.Throws<DomainException>(() => NewOrder().Confirm(Now));
    }

    [Fact]
    public void Confirming_raises_an_event()
    {
        var order = ConfirmedOrder();

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        var confirmed = Assert.IsType<OrderConfirmed>(Assert.Single(order.DomainEvents));
        Assert.Equal(new OrderConfirmed(order.Id, order.CustomerId, Money.Of(200m, "BRL"), Now), confirmed);
    }

    [Fact]
    public void Confirming_twice_is_rejected_and_raises_no_second_event()
    {
        var order = ConfirmedOrder();

        Assert.Throws<DomainException>(() => order.Confirm(Now));
        Assert.Single(order.DomainEvents);
    }

    [Fact]
    public void Confirmed_order_items_are_frozen()
    {
        var order = ConfirmedOrder();

        Assert.Throws<DomainException>(() => order.AddItem(Mouse, Money.Of(10m, "BRL"), Quantity.Of(1)));
        Assert.Throws<DomainException>(() => order.RemoveItem(Keyboard));
    }

    [Fact]
    public void Draft_order_cannot_be_shipped()
    {
        Assert.Throws<DomainException>(() => OrderWithKeyboard().Ship());
    }

    [Fact]
    public void Draft_and_confirmed_orders_can_be_cancelled()
    {
        var draft = NewOrder();
        var confirmed = ConfirmedOrder();
        draft.Cancel();
        confirmed.Cancel();

        Assert.Equal(OrderStatus.Cancelled, draft.Status);
        Assert.Equal(OrderStatus.Cancelled, confirmed.Status);
    }

    [Fact]
    public void Shipped_order_cannot_be_cancelled()
    {
        var order = ConfirmedOrder();
        order.Ship();

        Assert.Throws<DomainException>(order.Cancel);
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void Every_change_bumps_the_version()
    {
        var order = NewOrder();
        var before = order.Version;
        order.AddItem(Mouse, Money.Of(10m, "BRL"), Quantity.Of(1));

        Assert.Equal(before + 1, order.Version);
    }
}
