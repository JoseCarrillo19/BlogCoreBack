using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class EventoEditDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public IFormFile? Imagen { get; set; }

        public string ModificadoPor { get; set; } = default!;
        public DateTime FechaEvento { get; set; }
        public int? CupoMaximo { get; set; }
        public string? Ubicacion { get; set; }
    }
}
