using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.ReadModels;

namespace BlogCoreBack.Domain.Repositories
{
    public interface IPublicacionRepository
    {
        Task<IEnumerable<Publicacion>> GetAllAsync();
        Task<(IReadOnlyList<PublicacionListRow> Items, int TotalCount)> GetPagedAsync(
            int? categoriaId,
            int page,
            int pageSize);
        Task<(IReadOnlyList<PublicacionListRow> Items, int TotalCount)> GetDestacadasPagedAsync(
            int page,
            int pageSize);
        Task<Publicacion?> GetByIdAsync(int id);
        Task<int> CreateAsync(Publicacion entity);
        Task<bool> UpdateAsync(Publicacion entity);
        Task<bool> DeleteAsync(int id);
        Task RegistrarVistaAsync(VistaPublicacion vista);
        Task<int> ObtenerTotalVistasAsync(int publicacionId);
        Task<byte[]?> GetDocumentoPdfAsync(int id);
        Task<byte[]?> GetImagenAsync(int id);
    }
}
