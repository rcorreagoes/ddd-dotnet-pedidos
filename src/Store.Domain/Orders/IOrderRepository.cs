namespace Store.Domain.Orders;

/// <summary>
/// Repositório: parece uma coleção de pedidos. Há um por agregado, e não um por tabela;
/// por isso não existe um repositório de OrderLine.
/// </summary>
public interface IOrderRepository
{
    Task<Order?> FindAsync(OrderId id, CancellationToken cancellationToken);

    void Add(Order order);
}
