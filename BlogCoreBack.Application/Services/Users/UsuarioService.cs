using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BCrypt.Net;
using BlogCoreBack.Application.DTOs.User;

using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Users;
namespace BlogCoreBack.Application.Services.Users;

public class UsuarioService : IUsuarioService
{
	private readonly IUsuarioControlRepository _usuarioRepository;

	public UsuarioService(IUsuarioControlRepository usuarioRepository)
	{
		_usuarioRepository = usuarioRepository;
	}

	public async Task<IEnumerable<UsuarioResponseDto>> GetAllAsync()
	{
		return (await _usuarioRepository.GetAllAsync()).Select((Usuario u) => new UsuarioResponseDto
		{
			Id = u.Id,
			FirstName = u.FirstName,
			LastName = u.LastName,
			Email = u.Email,
			PhoneNumber = u.PhoneNumber,
			RolId = u.RolId,
            RolNombre = (u.Rol?.Nombre ?? string.Empty),
            Activo = u.Activo,
            FechaRegistro = u.FechaRegistro,
            PendienteRevision = u.PendienteRevision
        });
    }

    public async Task<UsuarioResponseDto?> GetByIdAsync(int id)
    {
        Usuario u = await _usuarioRepository.GetByIdAsync(id);
        if (u == null)
        {
            return null;
        }
        return MapUsuario(u);
    }

    private static UsuarioResponseDto MapUsuario(Usuario u) => new()
    {
        Id = u.Id,
        FirstName = u.FirstName,
        LastName = u.LastName,
        Email = u.Email,
        PhoneNumber = u.PhoneNumber,
        RolId = u.RolId,
        RolNombre = u.Rol?.Nombre ?? string.Empty,
        Activo = u.Activo,
        FechaRegistro = u.FechaRegistro,
        PendienteRevision = u.PendienteRevision
    };

	public async Task<int> CreateAsync(UsuarioCreateDto dto)
	{
		Usuario nuevoUsuario = new Usuario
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
		Usuario usuario = await _usuarioRepository.GetByIdAsync(dto.Id);
		if (usuario == null)
		{
			return false;
		}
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
        Usuario usuario = await _usuarioRepository.GetByIdAsync(dto.Id);
        if (usuario == null)
        {
            return false;
        }
        usuario.Activo = dto.Activo;
        usuario.FechaModificacion = DateTime.UtcNow;
        usuario.ModificadoPor = dto.ModificadoPor;
        return await _usuarioRepository.UpdateAsync(usuario);
    }

    public async Task<IEnumerable<RolResponseDto>> GetRolesAsync()
    {
        return (await _usuarioRepository.GetRolesAsync())
            .Select(r => new RolResponseDto
            {
                Id = r.Id,
                Nombre = r.Nombre
            });
    }

    public async Task<IEnumerable<UsuarioResponseDto>> GetPendientesRevisionAsync()
    {
        return (await _usuarioRepository.GetPendientesRevisionAsync())
            .Select(MapUsuario);
    }

    public async Task<bool> RevisarRegistroAsync(UsuarioRevisarDto dto)
    {
        return await _usuarioRepository.RevisarRegistroAsync(
            dto.Id,
            dto.RolId,
            dto.ModificadoPor);
    }
}
