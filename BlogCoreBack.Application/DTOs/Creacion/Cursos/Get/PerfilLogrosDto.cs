namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

public class PerfilLogrosDto
{
    public int TotalCursosCompletados { get; set; }
    public int TotalInsignias { get; set; }
    public List<CursoLogroPerfilDto> CursosCompletados { get; set; } = [];
    public List<InsigniaUsuarioDto> Insignias { get; set; } = [];
}
