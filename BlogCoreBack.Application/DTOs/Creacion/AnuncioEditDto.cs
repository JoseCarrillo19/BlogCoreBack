namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class AnuncioEditDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public string ModificadoPor { get; set; } = default!;
    }
}
