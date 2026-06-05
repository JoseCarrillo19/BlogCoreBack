namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class CursoFormDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public string DescripcionLarga { get; set; } = default!;
        public string? VideoIntroUrl { get; set; }
        public int AutorId { get; set; }
        public bool PuedeEditar { get; set; }
        public string? ImagenBase64 { get; set; }
        public List<ModuloFormDto> Modulos { get; set; } = new();
    }
}
