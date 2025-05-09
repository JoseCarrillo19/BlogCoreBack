namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class AnuncioCreateDto
    {
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public string CreadoPor { get; set; } = default!;
    }
}
