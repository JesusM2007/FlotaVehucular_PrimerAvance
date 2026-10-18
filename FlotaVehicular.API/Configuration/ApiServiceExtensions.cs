using FlotaVehicular.API.Filters;
using FlotaVehicular.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace FlotaVehicular.API.Configuration;

public static class ApiServiceExtensions
{
    public static IMvcBuilder AddApiControllers(this IServiceCollection services) =>
        services.AddControllers(options => options.Filters.Add<ApiErrorResultFilter>())
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(entry => entry.Key, entry => entry.Value!.Errors
                            .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                                ? "El valor enviado no es válido." : error.ErrorMessage).ToArray());

                    return new BadRequestObjectResult(new ApiErrorResponse(
                        "VALIDATION_ERROR", "Revise los campos indicados.",
                        DateTimeOffset.UtcNow, context.HttpContext.TraceIdentifier, errors));
                };
            });
}
