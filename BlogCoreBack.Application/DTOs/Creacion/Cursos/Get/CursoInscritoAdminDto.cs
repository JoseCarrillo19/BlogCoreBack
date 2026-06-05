namespace BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

public class CursoInscritoAdminDto
{
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = default!;
    public string Apellido { get; set; } = default!;
    public bool TieneFotoPerfil { get; set; }
    public int PorcentajeCompletado { get; set; }
    public string Estado { get; set; } = default!;
    public decimal? CalificacionFinal { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFinalizacion { get; set; }
}
