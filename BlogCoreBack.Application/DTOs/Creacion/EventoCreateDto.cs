using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class EventoCreateDto
    {
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public IFormFile? Imagen { get; set; }
        public DateTime FechaEvento { get; set; }
        public int? CupoMaximo { get; set; }
        public string? Ubicacion { get; set; }

        public string CreadoPor { get; set; } = default!;
    }
}
