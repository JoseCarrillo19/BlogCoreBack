using System;
using System.Threading.Tasks;
using BCrypt.Net;
using BlogCoreBack.Application.DTOs.Auth;

using BlogCoreBack.Application.Common.Security;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Auth;
namespace BlogCoreBack.Application.Services.Auth;

public class RegistroService : IRegistroService
{
	private readonly IUsuarioRepository _usuarioRepo;

	public RegistroService(IUsuarioRepository usuarioRepo)
	{
		_usuarioRepo = usuarioRepo;
	}

	public async Task RegistrarAsync(RegisterDTO request)
	{
		string passwordDesencriptado = EncriptadorAES.Decrypt(request.Password);
		if (await _usuarioRepo.EmailExisteAsync(request.Email))
		{
			throw new Exception("El correo ya se encuentra registrado.");
		}
		Usuario usuario = new Usuario
		{
			FirstName = request.FirstName,
			LastName = request.LastName,
			Email = request.Email,
			PhoneNumber = request.PhoneNumber,
			PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordDesencriptado),
			RolId = request.RolId
		};
		await _usuarioRepo.RegistrarUsuarioAsync(usuario);
	}
}
