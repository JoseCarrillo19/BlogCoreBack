namespace BlogCoreBack.Domain.Entities
{
    public class Publicacion
    {
        public int Id { get; set; }
        public string TituloCorto { get; set; } = default!;
        public string TituloLargo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public string DescripcionLarga { get; set; } = default!;
        public string? VideoYoutubeUrl { get; set; }
        public byte[]? Imagen { get; set; }         
        public byte[]? DocumentoPdf { get; set; }

        public string Categoria { get; set; } = default!;

        public string CreadoPor { get; set; } = default!;
        public string? ModificadoPor { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }
    }
}
