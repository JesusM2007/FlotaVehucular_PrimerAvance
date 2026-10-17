namespace FlotaVehicular.Domain.Exceptions;

public sealed class ConflictException : BusinessException
{
    public ConflictException(string message)
        : base("CONFLICT", message)
    {
    }
}
