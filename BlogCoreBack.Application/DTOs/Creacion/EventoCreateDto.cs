namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class EventoCreateDto
    {
        public string Titulo { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public byte[]? Imagen { get; set; }

        public string CreadoPor { get; set; } = default!;
    }
}
