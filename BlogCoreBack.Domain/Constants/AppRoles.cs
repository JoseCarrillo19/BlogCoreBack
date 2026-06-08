namespace BlogCoreBack.Domain.Constants;

/// <summary>
/// Nombres de rol en minúsculas (alineados con el front y el claim JWT).
/// </summary>
public static class AppRoles
{
    public const string SuperAdmin = "superadmin";
    public const string Admin = "admin";
    public const string Usuario = "usuario";
    public const string Miembro = "miembro";

    public const string AdminOrSuperAdmin = $"{SuperAdmin},{Admin}";
    public const string AllAuthenticated = $"{SuperAdmin},{Admin},{Usuario},{Miembro}";
}
