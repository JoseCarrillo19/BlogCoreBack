using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface IPublicacionRepository
    {
        Task<IEnumerable<Publicacion>> GetAllAsync();
        Task<Publicacion?> GetByIdAsync(int id);
        Task<int> CreateAsync(Publicacion entity);
        Task<bool> UpdateAsync(Publicacion entity);
        Task<bool> DeleteAsync(int id);
        Task RegistrarVistaAsync(VistaPublicacion vista);
        Task<int> ObtenerTotalVistasAsync(int publicacionId);
    }
}
