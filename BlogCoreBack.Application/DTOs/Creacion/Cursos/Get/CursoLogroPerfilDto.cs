namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

public class CursoLogroPerfilDto
{
    public int CursoId { get; set; }
    public string Titulo { get; set; } = default!;
    public decimal CalificacionFinal { get; set; }
    public DateTime? FechaFinalizacion { get; set; }
    public bool TieneInsigniaPerfecta { get; set; }
}
