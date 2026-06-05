namespace BlogCoreBack.Application.DTOs.Oracion;

public class CrearOracionPeticionDto
{
    public string Titulo { get; set; } = default!;
    public string Contenido { get; set; } = default!;
    public bool EsPublica { get; set; } = true;
}
