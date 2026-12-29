using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Orders;

namespace Store.Infrastructure.Persistence;

/// <summary>Todo o mapeamento fica aqui: o domínio não sabe que existe um banco.</summary>
internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> order)
    {
        order.HasKey(o => o.Id);
        order.Property(o => o.Id).HasConversion(id => id.Value, value => OrderId.Of(value)).ValueGeneratedNever();
        order.Property(o => o.CustomerId).HasConversion(id => id.Value, value => CustomerId.Of(value));
        order.Property(o => o.Currency).HasMaxLength(3);
        order.Property(o => o.Status).HasConversion<string>();
        order.Property(o => o.Version).IsConcurrencyToken();
        order.Ignore(o => o.Total);
        order.Ignore(o => o.DomainEvents);

        order.OwnsMany(o => o.Lines, line =>
        {
            line.ToTable("OrderLines");
            line.WithOwner().HasForeignKey("OrderId");
            line.HasKey("OrderId", nameof(OrderLine.ProductId));
            line.Property(l => l.ProductId)
                .HasConversion(id => id.Value, value => ProductId.Of(value))
                .ValueGeneratedNever();
            line.Property(l => l.Quantity).HasConversion(q => q.Value, value => Quantity.Of(value));
            line.Ignore(l => l.Subtotal);

            line.OwnsOne(l => l.UnitPrice, price =>
            {
                price.Property(p => p.Amount).HasColumnName("UnitPrice");
                price.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
            line.Navigation(l => l.UnitPrice).IsRequired();
        });

        // O EF preenche a lista privada; a propriedade pública continua somente leitura.
        order.Navigation(o => o.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
