namespace BlogCoreBack.Domain.Models;

public class RankingUsuarioDatos
{
    public int UsuarioId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public int CursosCompletados { get; set; }
    public int TotalInsignias { get; set; }
    public double SumaCalificacionesCursos { get; set; }
    public bool TieneFotoPerfil { get; set; }
}
