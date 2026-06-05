namespace BlogCoreBack.Application.DTOs.Oracion;

public class ActualizarEstadoOracionDto
{
    public string Estado { get; set; } = default!;
    public string? NotaRespuesta { get; set; }
}
