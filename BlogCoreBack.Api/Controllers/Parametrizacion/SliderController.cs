using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.DTOs.Parametrizacion.Slider;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Parametrizacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class SliderController(ISliderService sliderService) : ControllerBase
    {
        private readonly ISliderService _sliderService = sliderService;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SliderResponseDto>>> GetAll()
        {
            var sliders = await _sliderService.GetAllAsync();
            return Ok(sliders);
        }

        [HttpGet("{id}/imagen")]
        public async Task<IActionResult> ObtenerImagen(int id)
        {
            var imagen = await _sliderService.GetImagenAsync(id);
            if (imagen is null)
                return NotFound();

            return File(imagen.Value.Data, imagen.Value.ContentType);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SliderResponseDto>> GetById(int id)
        {
            var slider = await _sliderService.GetByIdAsync(id);
            if (slider == null) return NotFound();
            return Ok(slider);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<int>> Create([FromForm] SliderCreateDto dto)
        {
            var id = await _sliderService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> Update(int id, [FromForm] SliderEditDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var updated = await _sliderService.UpdateAsync(dto);
            return updated ? NoContent() : NotFound();
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _sliderService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPatch("estado/{id}")]
        public async Task<ActionResult> ToggleEstado(int id, [FromBody] SliderToggleEstadoDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var result = await _sliderService.ToggleEstadoAsync(dto);
            return result ? NoContent() : NotFound();
        }
    }
}
