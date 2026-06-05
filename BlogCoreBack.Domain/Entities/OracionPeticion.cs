namespace BlogCoreBack.Domain.Entities;

public class OracionPeticion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public string Titulo { get; set; } = default!;
    public string Contenido { get; set; } = default!;
    public bool EsPublica { get; set; } = true;
    public string Estado { get; set; } = Constants.OracionEstados.Activa;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaActualizacion { get; set; }
    public string? NotaRespuesta { get; set; }

    public ICollection<OracionIntercesion> Intercesiones { get; set; } = [];
}
