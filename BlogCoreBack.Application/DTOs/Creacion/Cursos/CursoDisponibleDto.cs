namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class CursoDisponibleDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public string? ImagenBase64 { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
