namespace BlogCoreBack.Application.DTOs.Mural;

public class MuralPublicacionModeracionDto
{
    public int Id { get; set; }
    public string Contenido { get; set; } = default!;
    public string Autor { get; set; } = default!;
    public DateTime FechaCreacion { get; set; }
}
