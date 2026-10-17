using FlotaVehicular.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FlotaVehicular.API.Filters;

// Unifica los errores devueltos directamente por los controladores existentes.
public sealed class ApiErrorResultFilter : IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        int? statusCode = context.Result switch
        {
            ObjectResult result => result.StatusCode,
            StatusCodeResult result => result.StatusCode,
            _ => null
        };

        if (statusCode is null or < 400 ||
            context.Result is ObjectResult { Value: ApiErrorResponse })
            return;

        var (code, defaultMessage) = statusCode switch
        {
            400 => ("VALIDATION_ERROR", "La solicitud contiene datos inválidos."),
            404 => ("NOT_FOUND", "No se encontró el recurso solicitado."),
            409 => ("CONFLICT", "La operación entra en conflicto con el estado del recurso."),
            >= 500 => ("INTERNAL_ERROR", "Ocurrió un error inesperado al procesar la solicitud."),
            _ => ("REQUEST_ERROR", "No se pudo completar la solicitud.")
        };

        string message = statusCode < 500 && context.Result is ObjectResult { Value: string detail }
            ? detail : defaultMessage;

        context.Result = new ObjectResult(new ApiErrorResponse(
            code, message, DateTimeOffset.UtcNow, context.HttpContext.TraceIdentifier))
        {
            StatusCode = statusCode
        };
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
