namespace BlogCoreBack.Domain.Entities
{
    public class Versiculo
    {
        public int Id { get; set; }
        public string Cita { get; set; } = null!;
        public string Texto { get; set; } = null!;
        public DateTime FechaMostrar { get; set; }
        public string CreadoPor { get; set; } = null!;
        public string? ModificadoPor { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }
        public bool Activo { get; set; } = true;
    }

}
