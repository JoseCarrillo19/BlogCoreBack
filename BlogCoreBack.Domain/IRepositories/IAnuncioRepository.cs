using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface IAnuncioRepository
    {
        Task<IEnumerable<Anuncio>> GetAllAsync();
        Task<Anuncio?> GetByIdAsync(int id);
        Task<int> CreateAsync(Anuncio entity);
        Task<bool> UpdateAsync(Anuncio entity);
        Task<bool> DeleteAsync(int id);
    }
}
