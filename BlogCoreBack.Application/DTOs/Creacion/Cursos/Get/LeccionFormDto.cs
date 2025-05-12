namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class LeccionFormDto
    {
        public string Titulo { get; set; } = default!;
        public string? ContenidoHtml { get; set; }
        public string? VideoUrl { get; set; }
        public int Orden { get; set; }
        public List<PreguntaFormDto> Preguntas { get; set; } = new();
    }
}
