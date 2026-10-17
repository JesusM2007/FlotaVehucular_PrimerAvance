namespace FlotaVehicular.Domain.Exceptions;

public sealed class BusinessValidationException : BusinessException
{
    public BusinessValidationException(string message)
        : base("VALIDATION_ERROR", message)
    {
    }
}
