using Microsoft.EntityFrameworkCore;
using Store.Domain.Orders;

namespace Store.Infrastructure.Persistence;

internal sealed class OrderRepository(StoreDbContext db) : IOrderRepository
{
    // As linhas vêm junto: um agregado é sempre carregado inteiro.
    public Task<Order?> FindAsync(OrderId id, CancellationToken cancellationToken) =>
        db.Orders.SingleOrDefaultAsync(order => order.Id == id, cancellationToken);

    public void Add(Order order) => db.Orders.Add(order);
}
