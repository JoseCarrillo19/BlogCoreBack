namespace BlogCoreBack.Domain.ReadModels;

public class ComentarioListItem
{
    public int Id { get; set; }
    public string Contenido { get; set; } = default!;
    public int UsuarioId { get; set; }
    public string AutorFirstName { get; set; } = default!;
    public string AutorLastName { get; set; } = default!;
    public bool TieneFotoPerfil { get; set; }
    public DateTime FechaCreacion { get; set; }
}
