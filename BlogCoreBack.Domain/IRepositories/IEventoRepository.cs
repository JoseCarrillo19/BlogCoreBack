using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface IEventoRepository
    {
        Task<IEnumerable<Evento>> GetAllAsync();
        Task<Evento?> GetByIdAsync(int id);
        Task<int> CreateAsync(Evento entity);
        Task<bool> UpdateAsync(Evento entity);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Evento>> GetByFechaAsync(DateTime fecha);
    }
}
