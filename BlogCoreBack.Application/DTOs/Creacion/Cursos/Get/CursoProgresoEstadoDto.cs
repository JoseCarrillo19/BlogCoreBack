namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

public class CursoProgresoEstadoDto
{
    public int PorcentajeCompletado { get; set; }
    public string Estado { get; set; } = "En Progreso";
    public int? LeccionActualId { get; set; }
    public List<int> LeccionesCompletadasIds { get; set; } = [];
}
