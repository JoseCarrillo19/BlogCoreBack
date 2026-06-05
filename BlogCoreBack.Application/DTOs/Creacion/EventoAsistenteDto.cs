namespace BlogCoreBack.Application.DTOs.Creacion;

public class EventoAsistenteDto
{
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = default!;
    public string Apellido { get; set; } = default!;
    public bool TieneFotoPerfil { get; set; }
}
