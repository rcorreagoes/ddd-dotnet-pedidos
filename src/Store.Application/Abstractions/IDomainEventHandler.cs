using Store.Domain.Common;

namespace Store.Application.Abstractions;

/// <summary>Reage a eventos de domínio. Cada handler ignora os eventos que não lhe interessam.</summary>
public interface IDomainEventHandler
{
    Task HandleAsync(IDomainEvent domainEvent, CancellationToken cancellationToken);
}
