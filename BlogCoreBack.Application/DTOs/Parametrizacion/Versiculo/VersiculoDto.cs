namespace BlogCoreBack.Application.DTOs.Parametrizacion.Versiculo
{
    public class VersiculoDto
    {
        public int Id { get; set; }
        public string Cita { get; set; } = null!;
        public string Texto { get; set; } = null!;
        public DateTime FechaMostrar { get; set; }
        public bool Activo { get; set; }
    }
}
