using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class LeccionEditDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string? ContenidoHtml { get; set; }
        public string? VideoUrl { get; set; }
        public IFormFile? DocumentoAdjunto { get; set; }
        public int Orden { get; set; }

        public List<PreguntaEditDto> Preguntas { get; set; } = new();
    }

}
