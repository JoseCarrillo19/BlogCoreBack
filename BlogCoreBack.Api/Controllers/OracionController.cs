using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.DTOs.Oracion;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.AuthenticatedUser)]
public class OracionController(
    IOracionService oracionService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPeticiones(
        [FromQuery] string? estado,
        [FromQuery] bool soloMias = false)
    {
        var items = await oracionService.GetPeticionesAsync(
            currentUser.GetRequiredUserId(), estado, soloMias);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> CrearPeticion([FromBody] CrearOracionPeticionDto dto)
    {
        var creada = await oracionService.CrearPeticionAsync(
            dto, currentUser.GetRequiredUserId());
        return Ok(creada);
    }

    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> ActualizarEstado(
        int id, [FromBody] ActualizarEstadoOracionDto dto)
    {
        var actualizada = await oracionService.ActualizarEstadoAsync(
            id, dto, currentUser.GetRequiredUserId());
        return Ok(actualizada);
    }

    [HttpPost("{id}/orar")]
    public async Task<IActionResult> RegistrarIntercesion(int id)
    {
        var resultado = await oracionService.RegistrarIntercesionAsync(
            id, currentUser.GetRequiredUserId());
        return Ok(resultado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarPeticion(int id)
    {
        await oracionService.EliminarPeticionAsync(id, currentUser.GetRequiredUserId());
        return Ok(new { message = "Petición eliminada" });
    }
}
