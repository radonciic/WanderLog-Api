using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace WonderLog_Api.ExceptionHandling
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                ValidationException validationEx => (
                    StatusCodes.Status400BadRequest,
                    "Greška u validaciji",
                    string.Join(" ", validationEx.Errors.Select(e => e.ErrorMessage))
                ),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Došlo je do neočekivane greške",
                    "Molimo pokušajte ponovo kasnije."
                )
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Neočekivana greška: {Message}", exception.Message);
            else
                logger.LogWarning("Validacija nije uspela: {Message}", detail);

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path,
                Type = "https://tools.ietf.org/html/rfc7807"
            };

            if (exception is ValidationException validationException)
            {
                problemDetails.Extensions["errors"] = validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            }

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}