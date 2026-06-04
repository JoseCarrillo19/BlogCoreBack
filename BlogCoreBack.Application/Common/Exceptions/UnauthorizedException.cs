namespace BlogCoreBack.Application.Common.Exceptions;

public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Credenciales inválidas.")
        : base(message) { }
}
