using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.ReadModels;

namespace BlogCoreBack.Domain.Repositories
{
    public interface IComentarioRepository
    {
        Task<IEnumerable<ComentarioListItem>> GetByPublicacionIdAsync(int publicacionId);
        Task<Comentario?> GetByIdAsync(int id);
        Task<Comentario> AddAsync(Comentario comentario);
        Task UpdateAsync(Comentario comentario);
        Task DeleteAsync(Comentario comentario);
    }
}
