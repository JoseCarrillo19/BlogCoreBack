using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface IReaccionRepository
    {
        Task<bool> ExisteReaccionAsync(int usuarioId, int publicacionId);
        Task<Reaccion> AgregarReaccionAsync(Reaccion reaccion);
        Task<bool> EliminarReaccionAsync(int usuarioId, int publicacionId);
        Task<int> ContarReaccionesAsync(int publicacionId);
    }
}
