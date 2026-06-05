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
        public int? CupoMaximo { get; set; }
        public string? Ubicacion { get; set; }
        public int TotalAsistentes { get; set; }
        public bool YoAsisto { get; set; }
        public bool CupoLleno { get; set; }

        public string CreadoPor { get; set; } = default!;
        public string? ModificadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
