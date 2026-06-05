namespace BlogCoreBack.Domain.Entities.Curso;

public class CursoLeccionCompletada
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int CursoId { get; set; }
    public int LeccionId { get; set; }
    public DateTime FechaCompletada { get; set; } = DateTime.UtcNow;
}
