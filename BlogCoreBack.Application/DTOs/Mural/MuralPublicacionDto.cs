namespace BlogCoreBack.Application.DTOs.Mural;

public class MuralPublicacionDto
{
    public int Id { get; set; }
    public string Contenido { get; set; } = default!;
    public string Autor { get; set; } = default!;
    public int UsuarioId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int TotalComentarios { get; set; }
    public bool TieneFotoPerfil { get; set; }
}
