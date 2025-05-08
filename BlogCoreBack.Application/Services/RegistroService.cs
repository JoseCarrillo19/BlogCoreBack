using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Application.Utilities;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class RegistroService: IRegistroService
    {
        private readonly IUsuarioRepository _usuarioRepo;

        public RegistroService(IUsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        public async Task RegistrarAsync(RegisterDTO request)
        {
            var passwordDesencriptado = EncriptadorAES.Decrypt(request.Password);

            if (await _usuarioRepo.EmailExisteAsync(request.Email))
                throw new Exception("El correo ya se encuentra registrado.");

            var usuario = new Usuario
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
}
