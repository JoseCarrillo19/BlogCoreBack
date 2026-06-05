namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

public class CursoListadoDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = default!;
    public string DescripcionCorta { get; set; } = default!;
    public DateTime FechaCreacion { get; set; }
    public int TotalModulos { get; set; }
    public int TotalInscritos { get; set; }
    public bool PuedeEditar { get; set; }
    public bool PuedeEliminar { get; set; }
    public string? ImagenBase64 { get; set; }
}
