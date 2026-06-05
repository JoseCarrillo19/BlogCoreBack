namespace BlogCoreBack.Domain.ReadModels;

public class PublicacionListRow
{
    public int Id { get; set; }
    public string TituloCorto { get; set; } = default!;
    public string DescripcionCorta { get; set; } = default!;
    public string Categoria { get; set; } = default!;
    public int CategoriaId { get; set; }
    public string CreadoPor { get; set; } = default!;
    public DateTime FechaCreacion { get; set; }
    public bool TieneImagen { get; set; }
    public bool TieneDocumentoPdf { get; set; }
    public int TotalReacciones { get; set; }
    public int TotalComentarios { get; set; }
    public int TotalVistas { get; set; }
    public bool EsDestacado { get; set; }
    public int? TiempoLecturaMinutos { get; set; }
    public List<string> Etiquetas { get; set; } = [];
}
