using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class PublicacionEditDto
    {
        public int Id { get; set; }
        public string TituloCorto { get; set; } = default!;
        public string TituloLargo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public string DescripcionLarga { get; set; } = default!;
        public string? VideoYoutubeUrl { get; set; }
        public string Categoria { get; set; } = default!;

        public IFormFile? Imagen { get; set; }
        public IFormFile? DocumentoPdf { get; set; }

        public string ModificadoPor { get; set; } = default!;
    }
}
