namespace Store.Application.Abstractions;

/// <summary>Grava as alterações em uma transação e depois publica os eventos de domínio.</summary>
public interface IUnitOfWork
{
    Task CommitAsync(CancellationToken cancellationToken);
}
