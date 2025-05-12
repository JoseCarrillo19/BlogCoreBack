using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class LeccionCreateDto
    {
        public string Titulo { get; set; } = default!;
        public string? ContenidoHtml { get; set; }
        public string? VideoUrl { get; set; }
        public IFormFile? DocumentoAdjunto { get; set; }
        public int Orden { get; set; }

        public List<PreguntaCreateDto> Preguntas { get; set; } = new();
    }

}
