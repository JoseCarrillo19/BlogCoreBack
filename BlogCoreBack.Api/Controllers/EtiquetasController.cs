using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EtiquetasController(IPlatformRepository platformRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var etiquetas = await platformRepository.GetEtiquetasAsync();
        return Ok(etiquetas.Select(e => new { e.Id, e.Nombre }));
    }

    [Authorize(Policy = PolicyNames.ContentManagement)]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearEtiquetaRequest request)
    {
        var etiqueta = await platformRepository.CrearEtiquetaAsync(request.Nombre);
        return Ok(new { etiqueta.Id, etiqueta.Nombre });
    }
}

public class CrearEtiquetaRequest
{
    public string Nombre { get; set; } = default!;
}
