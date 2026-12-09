using GameOfDrones.Domain;
using Microsoft.AspNetCore.Diagnostics;

namespace GameOfDrones.Api;

// Traduce las reglas incumplidas del dominio a 400 Bad Request.
public sealed class GameExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not GameException)
        {
            return false;
        }

        context.Response.StatusCode = StatusCodes.Status400BadRequest;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails =
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Operación no válida",
                Detail = exception.Message
            }
        });
    }
}
