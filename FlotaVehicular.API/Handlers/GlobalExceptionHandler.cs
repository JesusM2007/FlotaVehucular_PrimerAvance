using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FlotaVehicular.API.Handlers
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // Identificar la petición que produjo el error
            var traceId = Activity.Current?.Id
                ?? httpContext.TraceIdentifier;

            var usuario = httpContext.User.Identity?.Name
                ?? "anónimo";

            // Determinar la respuesta según el error
            var (status, title, detail) = exception switch
            {
                BadHttpRequestException badRequest =>
                    (
                        badRequest.StatusCode,
                        "Bad Request",
                        "La solicitud no es válida."
                    ),

                DbUpdateException or
                SqlException { Number: 547 or 2601 or 2627 } =>
                    (
                        StatusCodes.Status409Conflict,
                        "Conflict",
                        "No se pudo guardar porque existen datos relacionados o duplicados."
                    ),

                _ =>
                    (
                        StatusCodes.Status500InternalServerError,
                        "Internal Server Error",
                        "Ocurrió un error inesperado."
                    )
            };

            // Guardar información del error en el log
            if (status >= 500)
            {
                _logger.LogError(
                    exception,
                    "Error {TraceId} en {Method} {Path}. Usuario: {Usuario}",
                    traceId,
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    usuario);
            }
            else
            {
                _logger.LogWarning(
                    exception,
                    "Error {StatusCode} {TraceId} en {Method} {Path}. Usuario: {Usuario}",
                    status,
                    traceId,
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    usuario);
            }

            // Responder usando el Result<T> del proyecto
            var result = Result<object>.Failure(
                status,
                title,
                $"{detail} Código de seguimiento: {traceId}.");

            httpContext.Response.StatusCode = status;

            await httpContext.Response.WriteAsJsonAsync(
                result,
                cancellationToken);

            return true;
        }
    }
}
