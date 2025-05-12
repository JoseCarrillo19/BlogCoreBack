using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Creacion.Cursos
{
    public class CursoEditDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public string DescripcionLarga { get; set; } = default!;
        public string? VideoIntroUrl { get; set; }
        public IFormFile? DocumentoPdf { get; set; }
        public IFormFile? ImagenDestacada { get; set; }
        public int AutorId { get; set; }

        public string Modulos { get; set; } = string.Empty;

    }

}
