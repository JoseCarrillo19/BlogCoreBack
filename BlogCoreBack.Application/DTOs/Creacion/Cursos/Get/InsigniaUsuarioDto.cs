namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

public class InsigniaUsuarioDto
{
    public int Id { get; set; }
    public int CursoId { get; set; }
    public string CursoTitulo { get; set; } = default!;
    public string Tipo { get; set; } = default!;
    public string Titulo { get; set; } = default!;
    public string Descripcion { get; set; } = default!;
    public DateTime FechaObtencida { get; set; }
}
