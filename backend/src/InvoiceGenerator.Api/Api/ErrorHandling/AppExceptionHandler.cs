using InvoiceGenerator.Api.Application.Auth;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceGenerator.Api.Api.ErrorHandling;

/// <summary>
/// Traduz exceções previstas em respostas Problem Details (RFC 9457).
/// Exceções não previstas seguem para o tratamento padrão (HTTP 500 sem detalhes internos).
/// </summary>
public sealed class AppExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        int? status = exception switch
        {
            InvalidCredentialsException => StatusCodes.Status401Unauthorized,
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            DomainRuleException => StatusCodes.Status422UnprocessableEntity,
            _ => null
        };

        if (status is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = status.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = status, Detail = exception.Message }
        });
    }
}
