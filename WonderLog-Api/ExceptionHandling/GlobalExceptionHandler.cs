using Microsoft.AspNetCore.Diagnostics;
using WonderLog.Application;
using FluentValidation;

namespace WonderLog_Api.ExceptionHandling
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, message) = exception switch
            {
                ValidationException validationEx => (
                    StatusCodes.Status400BadRequest,
                    string.Join(" ", validationEx.Errors.Select(e => e.ErrorMessage))
                ),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Došlo je do neočekivane greške. Molimo pokušajte ponovo kasnije."
                )
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Neočekivana greška: {Message}", exception.Message);
            else
                logger.LogWarning("Validacija nije uspela: {Message}", message);

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            var response = new GeneralResponseDto
            {
                IsSuccess = false,
                Message = message,
                Data = null
            };

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
