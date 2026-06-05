namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class CursoInscritoDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public int PorcentajeCompletado { get; set; }
        public string? ImagenBase64 { get; set; }
        public string Estado { get; set; } = default!;
        public decimal? CalificacionFinal { get; set; }
    }
}
