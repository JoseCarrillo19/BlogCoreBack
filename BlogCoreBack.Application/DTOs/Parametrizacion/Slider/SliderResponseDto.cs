namespace BlogCoreBack.Application.DTOs.Parametrizacion.Slider
{
    public class SliderResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public string? Imagen { get; set; }
        public bool TieneImagen { get; set; }
        public bool Estado { get; set; }
        public DateTime Fecha { get; set; }
        public string CreadoPor { get; set; } = default!;
        public string? ModificadoPor { get; set; }
    }
}
