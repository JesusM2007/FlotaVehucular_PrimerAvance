using FlotaVehicular.API.Models;
using FlotaVehicular.Domain.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation(
            "Inicio {Method} {Path}. TraceId: {TraceId}",
            context.Request.Method, context.Request.Path, context.TraceIdentifier);

        try
        {
            await _next(context);

            if (context.Response.StatusCode >= 400)
            {
                _logger.LogWarning(
                    "Solicitud rechazada {Method} {Path}. Estado: {StatusCode}. TraceId: {TraceId}",
                    context.Request.Method, context.Request.Path,
                    context.Response.StatusCode, context.TraceIdentifier);
            }
            else
            {
                _logger.LogInformation(
                    "Solicitud completada {Method} {Path}. Estado: {StatusCode}. TraceId: {TraceId}",
                    context.Request.Method, context.Request.Path,
                    context.Response.StatusCode, context.TraceIdentifier);
            }
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente cerró la conexión; no se intenta escribir una respuesta.
            _logger.LogInformation("Solicitud cancelada. TraceId: {TraceId}", context.TraceIdentifier);
            throw;
        }
        catch (Exception exception)
        {
            int statusCode = exception switch
            {
                BusinessValidationException => StatusCodes.Status400BadRequest,
                NotFoundException => StatusCodes.Status404NotFound,
                ConflictException => StatusCodes.Status409Conflict,
                // Cubre carreras entre la validación y la escritura en SQL Server.
                DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 or 547 } }
                    => StatusCodes.Status409Conflict,
                DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
                BadHttpRequestException { StatusCode: 400 or 413 } requestError => requestError.StatusCode,
                _ => StatusCodes.Status500InternalServerError
            };

            bool expected = statusCode != StatusCodes.Status500InternalServerError;

            if (expected)
            {
                _logger.LogWarning(exception,
                    "Fallo de negocio {Method} {Path}. Estado: {StatusCode}. TraceId: {TraceId}",
                    context.Request.Method, context.Request.Path, statusCode, context.TraceIdentifier);
            }
            else
            {
                _logger.LogError(exception,
                    "Error inesperado {Method} {Path}. TraceId: {TraceId}",
                    context.Request.Method, context.Request.Path, context.TraceIdentifier);
            }

            if (context.Response.HasStarted)
                throw;

            var error = new ApiErrorResponse(
                exception is BusinessException business ? business.Code : exception is BadHttpRequestException
                    ? "INVALID_REQUEST" : expected ? "CONFLICT" : "INTERNAL_ERROR",
                exception is BusinessException ? exception.Message : exception is BadHttpRequestException
                    ? "La solicitud es inválida o supera el tamaño permitido." : expected
                    ? "La operación entra en conflicto con datos existentes o relacionados. Consulte el recurso e intente de nuevo."
                    : "Ocurrió un error inesperado al procesar la solicitud.",
                DateTimeOffset.UtcNow,
                context.TraceIdentifier);

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(error, context.RequestAborted);
        }
    }
}
