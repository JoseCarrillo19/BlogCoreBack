namespace BlogCoreBack.Application.DTOs.Parametrizacion.Versiculo
{
    public class CrearVersiculoDto
    {
        public string Cita { get; set; } = null!;
        public string Texto { get; set; } = null!;
        public DateTime FechaMostrar { get; set; }
        public string CreadoPor { get; set; } = null!;
    }
}
