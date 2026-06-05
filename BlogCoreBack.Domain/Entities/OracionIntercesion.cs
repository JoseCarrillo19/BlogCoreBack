namespace BlogCoreBack.Domain.Entities;

public class OracionIntercesion
{
    public int Id { get; set; }
    public int OracionPeticionId { get; set; }
    public OracionPeticion? OracionPeticion { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime FechaOracion { get; set; } = DateTime.UtcNow;
}
