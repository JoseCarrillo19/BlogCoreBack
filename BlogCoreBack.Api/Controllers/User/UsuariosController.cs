using BlogCoreBack.Application.DTOs.User;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.User
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // GET: api/usuarios
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> GetAll()
        {
            var usuarios = await _usuarioService.GetAllAsync();
            return Ok(usuarios);
        }

        // GET: api/usuarios/5
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioResponseDto>> GetById(int id)
        {
            var usuario = await _usuarioService.GetByIdAsync(id);
            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        // PUT: api/usuarios/5
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UsuarioEditDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var success = await _usuarioService.UpdateAsync(dto);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // PATCH: api/usuarios/estado/5
        [Authorize]
        [HttpPatch("estado/{id}")]
        public async Task<ActionResult> ToggleEstado(int id, [FromBody] UsuarioUpdateEstadoDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var success = await _usuarioService.UpdateEstadoAsync(dto);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
