using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.Repositories
{
    public interface IComentarioRepository
    {
        Task<IEnumerable<Comentario>> GetByPublicacionIdAsync(int publicacionId);
        Task<Comentario?> GetByIdAsync(int id);
        Task<Comentario> AddAsync(Comentario comentario);
        Task UpdateAsync(Comentario comentario);
        Task DeleteAsync(Comentario comentario);
    }
}
