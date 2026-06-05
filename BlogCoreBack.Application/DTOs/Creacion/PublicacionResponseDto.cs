namespace BlogCoreBack.Application.DTOs.Creacion
{
    public class PublicacionResponseDto
    {
        public int Id { get; set; }
        public string TituloCorto { get; set; } = default!;
        public string TituloLargo { get; set; } = default!;
        public string DescripcionCorta { get; set; } = default!;
        public string DescripcionLarga { get; set; } = default!;
        public string? VideoYoutubeUrl { get; set; }
        public string Categoria { get; set; } = default!;
        public int CategoriaId { get; set; }
        public string? Imagen { get; set; }
        public bool TieneDocumentoPdf { get; set; }
        public string CreadoPor { get; set; } = default!;
        public string? ModificadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool EsDestacado { get; set; }
        public int? TiempoLecturaMinutos { get; set; }
        public List<string> Etiquetas { get; set; } = [];
    }
}
