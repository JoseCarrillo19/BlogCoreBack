using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Entities.Curso;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Persistence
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

        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Modulo> Modulos { get; set; }
        public DbSet<Leccion> Lecciones { get; set; }
        public DbSet<Pregunta> Preguntas { get; set; }
        public DbSet<OpcionPregunta> OpcionesPregunta { get; set; }
        public DbSet<CursoProgresoUsuario> CursoProgresoUsuarios { get; set; }
        public DbSet<CursoLeccionCompletada> CursoLeccionesCompletadas { get; set; }
        public DbSet<UsuarioInsigniaCurso> UsuarioInsigniasCurso { get; set; }
        public DbSet<Reaccion> Reacciones { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<VistaPublicacion> VistaPublicaciones { get; set; }
        public DbSet<Etiqueta> Etiquetas { get; set; }
        public DbSet<PublicacionEtiqueta> PublicacionEtiquetas { get; set; }
        public DbSet<EventoAsistencia> EventoAsistencias { get; set; }
        public DbSet<RegistroAuditoria> RegistrosAuditoria { get; set; }
        public DbSet<MuralPublicacion> MuralPublicaciones { get; set; }
        public DbSet<MuralComentario> MuralComentarios { get; set; }
        public DbSet<OracionPeticion> OracionPeticiones { get; set; }
        public DbSet<OracionIntercesion> OracionIntercesiones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Curso>()
                .HasOne(c => c.Autor)
                .WithMany()
                .HasForeignKey(c => c.AutorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CursoProgresoUsuario>()
                .HasOne(p => p.Usuario)
                .WithMany()
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CursoProgresoUsuario>()
                .HasOne(p => p.Curso)
                .WithMany(c => c.CursoProgresoUsuarios)
                .HasForeignKey(p => p.CursoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CursoLeccionCompletada>()
                .HasIndex(x => new { x.UsuarioId, x.CursoId, x.LeccionId })
                .IsUnique();

            modelBuilder.Entity<UsuarioInsigniaCurso>()
                .HasIndex(x => new { x.UsuarioId, x.CursoId, x.Tipo })
                .IsUnique();

            modelBuilder.Entity<UsuarioInsigniaCurso>()
                .HasOne(i => i.Usuario)
                .WithMany()
                .HasForeignKey(i => i.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UsuarioInsigniaCurso>()
                .HasOne(i => i.Curso)
                .WithMany()
                .HasForeignKey(i => i.CursoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comentario>()
               .HasOne(c => c.Publicacion)
               .WithMany()
               .HasForeignKey(c => c.PublicacionId);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId);

            modelBuilder.Entity<PublicacionEtiqueta>()
                .HasKey(pe => new { pe.PublicacionId, pe.EtiquetaId });

            modelBuilder.Entity<PublicacionEtiqueta>()
                .HasOne(pe => pe.Publicacion)
                .WithMany(p => p.PublicacionEtiquetas)
                .HasForeignKey(pe => pe.PublicacionId);

            modelBuilder.Entity<PublicacionEtiqueta>()
                .HasOne(pe => pe.Etiqueta)
                .WithMany(e => e.PublicacionEtiquetas)
                .HasForeignKey(pe => pe.EtiquetaId);

            modelBuilder.Entity<EventoAsistencia>()
                .HasIndex(x => new { x.EventoId, x.UsuarioId })
                .IsUnique();

            modelBuilder.Entity<EventoAsistencia>()
                .HasOne(a => a.Evento)
                .WithMany(e => e.Asistencias)
                .HasForeignKey(a => a.EventoId);

            modelBuilder.Entity<EventoAsistencia>()
                .HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MuralPublicacion>()
                .HasOne(p => p.Usuario)
                .WithMany()
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MuralComentario>()
                .HasOne(c => c.MuralPublicacion)
                .WithMany(p => p.Comentarios)
                .HasForeignKey(c => c.MuralPublicacionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MuralComentario>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OracionPeticion>(entity =>
            {
                entity.Property(p => p.Titulo).HasMaxLength(200);
                entity.Property(p => p.Estado).HasMaxLength(50);
                entity.HasOne(p => p.Usuario)
                    .WithMany()
                    .HasForeignKey(p => p.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<OracionIntercesion>()
                .HasOne(i => i.OracionPeticion)
                .WithMany(p => p.Intercesiones)
                .HasForeignKey(i => i.OracionPeticionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OracionIntercesion>()
                .HasOne(i => i.Usuario)
                .WithMany()
                .HasForeignKey(i => i.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OracionIntercesion>()
                .HasIndex(i => new { i.OracionPeticionId, i.UsuarioId })
                .IsUnique();
        }
    }
}
