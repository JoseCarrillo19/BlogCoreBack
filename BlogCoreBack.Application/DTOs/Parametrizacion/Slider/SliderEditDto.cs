using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Parametrizacion.Slider
{
    public class SliderEditDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public IFormFile? Imagen { get; set; }
        public bool Estado { get; set; }
        public DateTime Fecha { get; set; }
        public string ModificadoPor { get; set; } = default!;
    }
}
