namespace BlogCoreBack.Domain.Entities
{
    public class Evento
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public byte[]? Imagen { get; set; }

        public string? ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string CreadoPor { get; set; } = default!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime FechaEvento { get; set; }
        public int? CupoMaximo { get; set; }
        public string? Ubicacion { get; set; }

        public ICollection<EventoAsistencia> Asistencias { get; set; } = [];
    }
}
