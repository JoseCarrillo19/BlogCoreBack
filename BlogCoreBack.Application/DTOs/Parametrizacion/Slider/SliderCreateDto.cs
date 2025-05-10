using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Parametrizacion.Slider
{
    public class SliderCreateDto
    {
        public string Nombre { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public IFormFile? Imagen { get; set; }
        public bool Estado { get; set; } = true;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string CreadoPor { get; set; } = default!;
    }
}
