using BlogCoreBack.Application.DTOs.User;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioControlRepository _usuarioRepository;

        public UsuarioService(IUsuarioControlRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<IEnumerable<UsuarioResponseDto>> GetAllAsync()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();

            return usuarios.Select(u => new UsuarioResponseDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                RolId = u.RolId,
                RolNombre = u.Rol?.Nombre ?? string.Empty,
                Activo = u.Activo,
                FechaRegistro = u.FechaRegistro
            });
        }

        public async Task<UsuarioResponseDto?> GetByIdAsync(int id)
        {
            var u = await _usuarioRepository.GetByIdAsync(id);
            if (u == null) return null;

            return new UsuarioResponseDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                RolId = u.RolId,
                RolNombre = u.Rol?.Nombre ?? string.Empty,
                Activo = u.Activo,
                FechaRegistro = u.FechaRegistro
            };
        }

        public async Task<int> CreateAsync(UsuarioCreateDto dto)
        {
            var nuevoUsuario = new Usuario
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RolId = dto.RolId,
                PhoneNumber = dto.PhoneNumber,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            };

            return await _usuarioRepository.CreateAsync(nuevoUsuario);
        }

        public async Task<bool> UpdateAsync(UsuarioEditDto dto)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(dto.Id);
            if (usuario == null)
                return false;

            usuario.FirstName = dto.FirstName;
            usuario.LastName = dto.LastName;
            usuario.Email = dto.Email;
            usuario.PhoneNumber = dto.PhoneNumber;
            usuario.RolId = dto.RolId;
            usuario.Activo = dto.Activo;
            usuario.FechaModificacion = DateTime.UtcNow;
            usuario.ModificadoPor = dto.ModificadoPor;

            return await _usuarioRepository.UpdateAsync(usuario);
        }

        public async Task<bool> UpdateEstadoAsync(UsuarioUpdateEstadoDto dto)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(dto.Id);
            if (usuario == null)
                return false;

            usuario.Activo = dto.Activo;
            usuario.FechaModificacion = DateTime.UtcNow;
            usuario.ModificadoPor = dto.ModificadoPor;

            return await _usuarioRepository.UpdateAsync(usuario);
        }
    }
}
