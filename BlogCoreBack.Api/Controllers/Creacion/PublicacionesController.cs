using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Common.Models;
using BlogCoreBack.Application.DTOs.Creacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicacionesController : ControllerBase
    {
        private readonly IPublicacionService _publicacionService;
        private readonly ICurrentUserService _currentUser;

        public PublicacionesController(
            IPublicacionService publicacionService,
            ICurrentUserService currentUser)
        {
            _publicacionService = publicacionService;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<PublicacionListItemDto>>> GetPaged(
            [FromQuery] int? categoriaId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12)
        {
            var result = await _publicacionService.GetPagedAsync(categoriaId, page, pageSize);
            return Ok(result);
        }

        [HttpGet("destacadas")]
        public async Task<ActionResult<PagedResult<PublicacionListItemDto>>> GetDestacadas(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12)
        {
            var result = await _publicacionService.GetDestacadasPagedAsync(page, pageSize);
            return Ok(result);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpGet("completas")]
        public async Task<ActionResult<IEnumerable<PublicacionResponseDto>>> GetAllCompletas()
        {
            var publicaciones = await _publicacionService.GetAllAsync();
            return Ok(publicaciones);
        }

        [HttpGet("{id}/imagen")]
        public async Task<IActionResult> ObtenerImagen(int id)
        {
            var imagen = await _publicacionService.GetImagenAsync(id);
            if (imagen is null || imagen.Length == 0)
                return NotFound();

            return File(imagen, "image/png");
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PublicacionResponseDto>> GetById(int id)
        {
            var publicacion = await _publicacionService.GetByIdAsync(id);
            if (publicacion == null)
                return NotFound();

            return Ok(publicacion);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<int>> Create([FromForm] PublicacionCreateDto dto)
        {
            var id = await _publicacionService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> Update(int id, [FromForm] PublicacionEditDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID del recurso no coincide con el payload.");

            var updated = await _publicacionService.UpdateAsync(dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _publicacionService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpGet("{id}/descargar-pdf")]
        public async Task<IActionResult> DescargarPdf(int id)
        {
            var pdf = await _publicacionService.GetDocumentoPdfAsync(id);
            if (pdf is null || pdf.Length == 0)
                return NotFound("El documento PDF no existe.");

            return File(pdf, "application/pdf", $"publicacion_{id}.pdf");
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost("registrar/{publicacionId}")]
        public async Task<IActionResult> RegistrarVista(int publicacionId)
        {
            await _publicacionService.RegistrarVistaAsync(publicacionId, _currentUser.GetRequiredUserId());
            return Ok(new { mensaje = "Vista registrada correctamente" });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("total/{publicacionId}")]
        public async Task<IActionResult> ObtenerTotalVistas(int publicacionId)
        {
            var total = await _publicacionService.ObtenerTotalVistasAsync(publicacionId);
            return Ok(new { publicacionId, totalVistas = total });
        }
    }
}
