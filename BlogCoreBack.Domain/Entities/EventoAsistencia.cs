namespace BlogCoreBack.Domain.Entities;

public class EventoAsistencia
{
    public int Id { get; set; }
    public int EventoId { get; set; }
    public Evento? Evento { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}
