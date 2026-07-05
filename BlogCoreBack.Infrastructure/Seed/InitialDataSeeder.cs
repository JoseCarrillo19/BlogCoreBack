using BlogCoreBack.Domain.Constants;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BlogCoreBack.Infrastructure.Seed;

public static class InitialDataSeeder
{
    private const string SuperAdminEmail = "josecarloscarrillovillazon@gmail.com";
    private const string SuperAdminPassword = "Carrillo10!";
    private const string SuperAdminFirstName = "Jose Carlos";
    private const string SuperAdminLastName = "Carrillo";

    private static readonly string[] RoleNames =
    [
        AppRoles.SuperAdmin,
        AppRoles.Admin,
        AppRoles.Usuario,
        AppRoles.Miembro,
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        foreach (var roleName in RoleNames)
        {
            var exists = await db.Roles.AnyAsync(r => r.Nombre.ToLower() == roleName);
            if (!exists)
            {
                db.Roles.Add(new Rol { Nombre = roleName });
            }
        }

        await db.SaveChangesAsync();

        var superAdminExists = await db.Usuarios.AnyAsync(u => u.Email == SuperAdminEmail);
        if (superAdminExists)
        {
            Console.WriteLine($"El super admin \"{SuperAdminEmail}\" ya existe. No se insertó duplicado.");
            return;
        }

        var superAdminRoleId = await db.Roles
            .Where(r => r.Nombre.ToLower() == AppRoles.SuperAdmin)
            .Select(r => r.Id)
            .FirstAsync();

        db.Usuarios.Add(new Usuario
        {
            FirstName = SuperAdminFirstName,
            LastName = SuperAdminLastName,
            Email = SuperAdminEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(SuperAdminPassword),
            RolId = superAdminRoleId,
            PhoneNumber = string.Empty,
            Activo = true,
            PendienteRevision = false,
            FechaRegistro = DateTime.UtcNow,
        });

        await db.SaveChangesAsync();
        Console.WriteLine($"Super admin creado: {SuperAdminEmail}");
    }
}
