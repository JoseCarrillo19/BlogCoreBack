namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

public class CursoInscritosResumenDto
{
    public int CursoId { get; set; }
    public string CursoTitulo { get; set; } = default!;
    public int TotalInscritos { get; set; }
    public int TotalCompletados { get; set; }
    public decimal? PromedioNota { get; set; }
    public List<CursoInscritoAdminDto> Inscritos { get; set; } = new();
}
