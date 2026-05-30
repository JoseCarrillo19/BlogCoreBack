using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class ReaccionService(IReaccionRepository reaccionRepository) : IReaccionService
    {
        private readonly IReaccionRepository _reaccionRepository = reaccionRepository;

        public async Task<bool> DarReaccionAsync(int usuarioId, int publicacionId, string tipo = "like")
        {
            if (await _reaccionRepository.ExisteReaccionAsync(usuarioId, publicacionId))
                return false; 

            var reaccion = new Reaccion
            {
                UsuarioId = usuarioId,
                PublicacionId = publicacionId,
                Tipo = tipo
            };

            await _reaccionRepository.AgregarReaccionAsync(reaccion);
            return true;
        }

        public async Task<bool> QuitarReaccionAsync(int usuarioId, int publicacionId)
        {
            return await _reaccionRepository.EliminarReaccionAsync(usuarioId, publicacionId);
        }

        public async Task<int> ObtenerTotalReaccionesAsync(int publicacionId)
        {
            return await _reaccionRepository.ContarReaccionesAsync(publicacionId);
        }

        public async Task<bool> YaReaccionoAsync(int usuarioId, int publicacionId)
        {
            return await _reaccionRepository.ExisteReaccionAsync(usuarioId, publicacionId);
        }
    }
}
