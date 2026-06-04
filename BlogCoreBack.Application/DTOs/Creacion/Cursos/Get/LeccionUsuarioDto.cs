namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get
{
    public class LeccionUsuarioDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string? ContenidoHtml { get; set; }
        public string? VideoUrl { get; set; }
        public string? DocumentoAdjuntoBase64 { get; set; }

        public List<PreguntaUsuarioDto> Preguntas { get; set; } = [];
    }
}
