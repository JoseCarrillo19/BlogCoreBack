namespace BlogCoreBack.Domain.Constants;

public static class OracionEstados
{
    public const string Activa = "Activa";
    public const string EnOracion = "En Oración";
    public const string Respondida = "Respondida";

    public static readonly string[] Todos = [Activa, EnOracion, Respondida];
}
