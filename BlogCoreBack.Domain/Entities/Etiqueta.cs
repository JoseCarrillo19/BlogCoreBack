namespace BlogCoreBack.Domain.Entities;

public class Etiqueta
{
    public int Id { get; set; }
    public string Nombre { get; set; } = default!;
    public ICollection<PublicacionEtiqueta> PublicacionEtiquetas { get; set; } = [];
}

public class PublicacionEtiqueta
{
    public int PublicacionId { get; set; }
    public Publicacion? Publicacion { get; set; }
    public int EtiquetaId { get; set; }
    public Etiqueta? Etiqueta { get; set; }
}
