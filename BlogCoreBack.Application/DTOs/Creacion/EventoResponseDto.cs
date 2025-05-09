using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class EventoResponseDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public string? Imagen { get; set; }
        public DateTime FechaEvento { get; set; }

        public string CreadoPor { get; set; } = default!;
        public string? ModificadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
