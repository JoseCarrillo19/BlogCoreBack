using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicacionesController : ControllerBase
    {
        private readonly IPublicacionService _publicacionService;

        public PublicacionesController(IPublicacionService publicacionService)
        {
            _publicacionService = publicacionService;
        }

        // GET: api/publicaciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PublicacionResponseDto>>> GetAll()
        {
            var publicaciones = await _publicacionService.GetAllAsync();
            return Ok(publicaciones);
        }

        // GET: api/publicaciones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PublicacionResponseDto>> GetById(int id)
        {
            var publicacion = await _publicacionService.GetByIdAsync(id);
            if (publicacion == null)
                return NotFound();

            return Ok(publicacion);
        }

        // POST: api/publicaciones
        [Authorize]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<int>> Create([FromForm] PublicacionCreateDto dto)
        {
            var id = await _publicacionService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        // PUT: api/publicaciones/5
        [Authorize]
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

        // DELETE: api/publicaciones/5
        [Authorize]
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
            var publicacion = await _publicacionService.GetByIdAsync(id);
            if (publicacion?.DocumentoPdf == null)
                return NotFound("El documento PDF no existe.");

            return File(publicacion.DocumentoPdf, "application/pdf", $"publicacion_{id}.pdf");
        }

        [Authorize]
        [HttpPost("registrar/{publicacionId}")]
        public async Task<IActionResult> RegistrarVista(int publicacionId, [FromQuery] int? usuarioId = null)
        {
            await _publicacionService.RegistrarVistaAsync(publicacionId, usuarioId);
            return Ok(new { mensaje = "Vista registrada correctamente" });
        }

        [Authorize]
        [HttpGet("total/{publicacionId}")]
        public async Task<IActionResult> ObtenerTotalVistas(int publicacionId)
        {
            var total = await _publicacionService.ObtenerTotalVistasAsync(publicacionId);
            return Ok(new { publicacionId, totalVistas = total });
        }

    }
}
