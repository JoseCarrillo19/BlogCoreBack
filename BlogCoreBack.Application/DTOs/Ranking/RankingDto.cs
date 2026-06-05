namespace BlogCoreBack.Application.DTOs.Ranking;

public class RankingEntryDto
{
    public int Posicion { get; set; }
    public int UsuarioId { get; set; }
    public string NombreCompleto { get; set; } = default!;
    public string Iniciales { get; set; } = default!;
    public int CursosCompletados { get; set; }
    public int TotalInsignias { get; set; }
    public int PuntosInsignias { get; set; }
    public int PuntosCursos { get; set; }
    public int PuntajeTotal { get; set; }
    public bool EsUsuarioActual { get; set; }
    public bool TieneFotoPerfil { get; set; }
}

public class RankingResponseDto
{
    public List<RankingEntryDto> Entradas { get; set; } = [];
    public RankingEntryDto? MiPosicion { get; set; }
}
