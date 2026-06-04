namespace BlogCoreBack.Application.Common.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string resource)
        : base($"El recurso '{resource}' no fue encontrado.") { }
}
