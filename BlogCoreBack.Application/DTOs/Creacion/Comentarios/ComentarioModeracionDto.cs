namespace BlogCoreBack.Application.DTOs.Creacion.Comentarios;

public class ComentarioModeracionDto
{
    public int Id { get; set; }
    public string Contenido { get; set; } = default!;
    public string Autor { get; set; } = default!;
    public string PublicacionTitulo { get; set; } = default!;
    public int PublicacionId { get; set; }
    public DateTime FechaCreacion { get; set; }
}
