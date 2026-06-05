using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.Entities.Curso;

public class UsuarioInsigniaCurso
{
    public const string TipoPuntuacionPerfecta = "PuntuacionPerfecta";

    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int CursoId { get; set; }
    public string Tipo { get; set; } = TipoPuntuacionPerfecta;
    public DateTime FechaObtencida { get; set; } = DateTime.UtcNow;

    public Usuario Usuario { get; set; } = default!;
    public Curso Curso { get; set; } = default!;
}
