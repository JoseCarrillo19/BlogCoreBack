namespace BlogCoreBack.Domain.Entities.Curso
{
    public class Curso
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public string DescripcionLarga { get; set; } = default!;
        public string? VideoIntroUrl { get; set; }
        public byte[]? DocumentoPdf { get; set; }
        public byte[]? ImagenDestacada { get; set; }
        public int AutorId { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public ICollection<CursoProgresoUsuario> CursoProgresoUsuarios { get; set; } = new List<CursoProgresoUsuario>();
        public Usuario Autor { get; set; } = default!;
        public ICollection<Modulo> Modulos { get; set; } = new List<Modulo>();
    }

}
