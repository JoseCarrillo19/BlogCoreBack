using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Policy = PolicyNames.ContentManagement)]
public class AuditoriaController(IPlatformRepository platformRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetReciente([FromQuery] int top = 50)
    {
        var registros = await platformRepository.GetAuditoriaRecienteAsync(top);
        return Ok(registros.Select(r => new
        {
            r.Id,
            r.Entidad,
            r.EntidadId,
            r.Accion,
            r.UsuarioId,
            r.UsuarioNombre,
            r.FechaUtc
        }));
    }
}
