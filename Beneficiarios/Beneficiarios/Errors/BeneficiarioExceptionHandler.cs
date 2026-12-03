using Beneficiarios.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Beneficiarios.Errors;

public sealed class BeneficiarioExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            BeneficiarioInvalidoException invalido => new HttpValidationProblemDetails(
                new Dictionary<string, string[]> { [invalido.Campo] = [invalido.Message] })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Revisa los datos del beneficiario."
            },
            DocumentoDuplicadoException duplicado => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Documento duplicado",
                Detail = duplicado.Message
            },
            _ => null
        };

        if (problem is null)
        {
            return false;
        }

        context.Response.StatusCode = problem.Status!.Value;
        if (await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem
        }))
        {
            return true;
        }

        await context.Response.WriteAsJsonAsync(
            problem,
            problem.GetType(),
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}
