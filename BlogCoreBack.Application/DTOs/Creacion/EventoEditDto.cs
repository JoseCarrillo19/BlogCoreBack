namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class EventoEditDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public byte[]? Imagen { get; set; }

        public string ModificadoPor { get; set; } = default!;
    }
}
