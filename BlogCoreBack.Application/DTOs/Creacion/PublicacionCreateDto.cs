using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class PublicacionCreateDto
    {
        public string TituloCorto { get; set; } = default!;
        public string TituloLargo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public string DescripcionLarga { get; set; } = default!;
        public string? VideoYoutubeUrl { get; set; }
        public int CategoriaId { get; set; }
        public IFormFile? Imagen { get; set; }
        public IFormFile? DocumentoPdf { get; set; }
        public bool EsDestacado { get; set; }
        public int? TiempoLecturaMinutos { get; set; }
        /// <summary>Nombres separados por coma, ej: "fe, jóvenes"</summary>
        public string? Etiquetas { get; set; }
    }
}
