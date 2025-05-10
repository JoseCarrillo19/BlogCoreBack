using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface IVersiculoRepository
    {
        Task<List<Versiculo>> ObtenerTodosAsync();
        Task<Versiculo?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Versiculo versiculo);
        Task EditarAsync(Versiculo versiculo);
        Task EliminarAsync(int id);
        Task CambiarEstadoAsync(int id, bool activo);
    }

}
