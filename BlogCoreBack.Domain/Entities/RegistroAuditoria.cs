namespace BlogCoreBack.Domain.Entities;

public class RegistroAuditoria
{
    public int Id { get; set; }
    public string Entidad { get; set; } = default!;
    public int EntidadId { get; set; }
    public string Accion { get; set; } = default!;
    public int? UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = default!;
    public DateTime FechaUtc { get; set; } = DateTime.UtcNow;
}
