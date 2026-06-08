using System.Threading.Tasks;
using BCrypt.Net;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Domain.Constants;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Application.Interfaces.Auth;

namespace BlogCoreBack.Application.Services.Auth;

public class RegistroService(
    IUsuarioRepository usuarioRepo,
    IPasswordDecryptor passwordDecryptor) : IRegistroService
{
    public async Task RegistrarAsync(RegisterDTO request)
    {
        if (await usuarioRepo.EmailExisteAsync(request.Email))
            throw new ConflictException("El correo ya se encuentra registrado.");

        var password = passwordDecryptor.Decrypt(request.Password);
        var rolId = await usuarioRepo.ObtenerRolIdPorNombreAsync(AppRoles.Usuario);

        var usuario = new Usuario
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            RolId = rolId,
            PendienteRevision = true,
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        };

        await usuarioRepo.RegistrarUsuarioAsync(usuario);
    }
}
