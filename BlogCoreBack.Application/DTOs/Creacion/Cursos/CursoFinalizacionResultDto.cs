using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

namespace BlogCoreBack.Application.DTOs.Creacion.Cursos;

public class CursoFinalizacionResultDto
{
    public decimal CalificacionFinal { get; set; }
    public bool InsigniaObtenida { get; set; }
    public InsigniaUsuarioDto? Insignia { get; set; }
}
