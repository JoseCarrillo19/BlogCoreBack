namespace BlogCoreBack.Domain.Entities;

public class MuralComentario
{
    public int Id { get; set; }
    public string Contenido { get; set; } = default!;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaModificacion { get; set; }

    public int MuralPublicacionId { get; set; }
    public MuralPublicacion? MuralPublicacion { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
