namespace BlogCoreBack.Api.Authorization;

public static class PolicyNames
{
    public const string SuperAdminOnly = "SuperAdminOnly";
    public const string ContentManagement = "ContentManagement";
    public const string AuthenticatedUser = "AuthenticatedUser";
}
