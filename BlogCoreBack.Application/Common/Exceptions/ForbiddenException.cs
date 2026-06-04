namespace BlogCoreBack.Application.Common.Exceptions;

public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string message = "No tiene permiso para realizar esta acción.")
        : base(message) { }
}
