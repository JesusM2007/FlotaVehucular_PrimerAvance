namespace FlotaVehicular.Domain.Exceptions;

public sealed class NotFoundException : BusinessException
{
    public NotFoundException(string message)
        : base("NOT_FOUND", message)
    {
    }
}
