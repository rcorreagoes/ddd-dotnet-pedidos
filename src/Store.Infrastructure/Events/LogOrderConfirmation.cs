using Microsoft.Extensions.Logging;
using Store.Application.Abstractions;
using Store.Domain.Common;
using Store.Domain.Orders.Events;

namespace Store.Infrastructure.Events;

/// <summary>Só escreve no log. Em um sistema real, aqui sairia o e-mail para o cliente.</summary>
internal sealed class LogOrderConfirmation(ILogger<LogOrderConfirmation> logger) : IDomainEventHandler
{
    public Task HandleAsync(IDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        if (domainEvent is OrderConfirmed confirmed)
            logger.LogInformation(
                "Pedido {OrderId} confirmado: {Amount} {Currency}",
                confirmed.OrderId.Value, confirmed.Total.Amount, confirmed.Total.Currency);

        return Task.CompletedTask;
    }
}
