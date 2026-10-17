namespace FlotaVehicular.API.Models;

public sealed record ApiErrorResponse(
    string Code,
    string Message,
    DateTimeOffset Timestamp,
    string TraceId,
    IReadOnlyDictionary<string, string[]>? Errors = null);
