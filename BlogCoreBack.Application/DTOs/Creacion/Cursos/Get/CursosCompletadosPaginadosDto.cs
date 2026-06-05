namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

public class CursosCompletadosPaginadosDto
{
    public List<CursoLogroPerfilDto> Items { get; set; } = [];
    public int Total { get; set; }
    public int Pagina { get; set; }
    public int TamanoPagina { get; set; }
    public int TotalPaginas { get; set; }
}
