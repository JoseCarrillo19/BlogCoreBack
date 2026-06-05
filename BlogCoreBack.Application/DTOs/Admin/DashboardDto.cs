namespace BlogCoreBack.Application.DTOs.Admin;

public class DashboardDto
{
    public int UsuariosActivos { get; set; }
    public int PublicacionesRecientes { get; set; }
    public int CursosConInscripciones { get; set; }
    public int ComentariosPendientes { get; set; }
    public int EventosProximos { get; set; }
    public List<PublicacionStatDto> TopPublicaciones { get; set; } = [];
}

public class PublicacionStatDto
{
    public int PublicacionId { get; set; }
    public string Titulo { get; set; } = default!;
    public int TotalVistas { get; set; }
    public int TotalReacciones { get; set; }
}
