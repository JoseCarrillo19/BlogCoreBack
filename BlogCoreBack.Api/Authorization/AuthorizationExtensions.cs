using BlogCoreBack.Domain.Constants;
using Microsoft.AspNetCore.Authorization;

namespace BlogCoreBack.Api.Authorization;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyNames.SuperAdminOnly, policy =>
                policy.RequireRole(AppRoles.SuperAdmin));

            options.AddPolicy(PolicyNames.ContentManagement, policy =>
                policy.RequireRole(AppRoles.SuperAdmin, AppRoles.Admin));

            options.AddPolicy(PolicyNames.AuthenticatedUser, policy =>
                policy.RequireRole(
                    AppRoles.SuperAdmin,
                    AppRoles.Admin,
                    AppRoles.Usuario,
                    AppRoles.Miembro));
        });

        return services;
    }
}
