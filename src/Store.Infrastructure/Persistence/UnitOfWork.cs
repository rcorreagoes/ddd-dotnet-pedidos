using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Store.Application.Abstractions;
using Store.Domain.Common;

namespace Store.Infrastructure.Persistence;

internal sealed class UnitOfWork(StoreDbContext db, IEnumerable<IDomainEventHandler> handlers) : IUnitOfWork
{
    private const int SqliteConstraintViolation = 19;

    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        var aggregates = db.ChangeTracker.Entries<AggregateRoot>().Select(entry => entry.Entity).ToList();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsConflict(exception))
        {
            throw new ConcurrencyException(exception);
        }

        var events = aggregates.SelectMany(aggregate => aggregate.DomainEvents).ToList();
        aggregates.ForEach(aggregate => aggregate.ClearDomainEvents());

        // Os eventos saem depois do commit. Se o processo cair neste ponto, eles se perdem:
        // em produção, use o padrão Outbox.
        foreach (var domainEvent in events)
            foreach (var handler in handlers)
                await handler.HandleAsync(domainEvent, cancellationToken);
    }

    // Duas inclusões simultâneas do mesmo produto podem bater na chave antes de bater na versão.
    private static bool IsConflict(DbUpdateException exception) =>
        exception is DbUpdateConcurrencyException
        || exception.InnerException is SqliteException { SqliteErrorCode: SqliteConstraintViolation };
}
