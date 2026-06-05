namespace BlogCoreBack.Application.DTOs.Oracion;

public class OracionPeticionDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Autor { get; set; } = default!;
    public bool TieneFotoPerfil { get; set; }
    public string Titulo { get; set; } = default!;
    public string Contenido { get; set; } = default!;
    public bool EsPublica { get; set; }
    public string Estado { get; set; } = default!;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public string? NotaRespuesta { get; set; }
    public int TotalOraciones { get; set; }
    public bool YoIntercedi { get; set; }
    public bool EsMia { get; set; }
}
