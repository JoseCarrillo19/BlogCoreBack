using BlogCoreBack.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Datos
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Anuncio> Anuncios { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Versiculo> Versiculos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }


    }
}
