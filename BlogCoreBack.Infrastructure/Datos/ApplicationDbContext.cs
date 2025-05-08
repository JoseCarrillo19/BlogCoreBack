using BlogCoreBack.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Datos
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}
