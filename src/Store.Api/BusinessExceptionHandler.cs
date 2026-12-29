using Microsoft.AspNetCore.Diagnostics;
using Store.Application.Abstractions;
using Store.Application.Orders;
using Store.Domain.Common;

namespace Store.Api;

/// <summary>Traduz erros conhecidos para HTTP. O domínio não sabe o que é um status code.</summary>
internal sealed class BusinessExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        int? status = exception switch
        {
            DomainException => StatusCodes.Status422UnprocessableEntity,
            OrderNotFoundException => StatusCodes.Status404NotFound,
            ConcurrencyException => StatusCodes.Status409Conflict,
            _ => null
        };

        if (status is null)
            return false;

        await Results.Problem(detail: exception.Message, statusCode: status).ExecuteAsync(context);
        return true;
    }
}
