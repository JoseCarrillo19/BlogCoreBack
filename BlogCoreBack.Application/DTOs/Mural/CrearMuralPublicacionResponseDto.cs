namespace BlogCoreBack.Application.DTOs.Mural;

public class CrearMuralPublicacionResponseDto
{
    public int Id { get; set; }
    public bool EnRevision { get; set; }
    public string Mensaje { get; set; } = default!;
}
