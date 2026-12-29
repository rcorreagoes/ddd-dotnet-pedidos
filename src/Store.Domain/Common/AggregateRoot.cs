namespace Store.Domain.Common;

/// <summary>
/// Raiz de agregado: a única porta de entrada para alterar os objetos que ela protege.
/// </summary>
public abstract class AggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Muda a cada alteração. Permite recusar duas alterações simultâneas que,
    /// juntas, quebrariam uma regra do agregado.
    /// </summary>
    public int Version { get; private set; }

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    protected void MarkChanged() => Version++;
}
