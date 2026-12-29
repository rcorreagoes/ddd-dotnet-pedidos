namespace Store.Domain.Common;

/// <summary>Algo relevante para o negócio que já aconteceu. Por isso o nome fica no passado.</summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
