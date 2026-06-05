namespace BlogCoreBack.Domain.Entities;

public class MuralPublicacion
{
    public int Id { get; set; }
    public string Contenido { get; set; } = default!;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public bool Aprobado { get; set; }
    public bool Rechazado { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public int? AprobadoPorUsuarioId { get; set; }

    public ICollection<MuralComentario> Comentarios { get; set; } = [];
}
