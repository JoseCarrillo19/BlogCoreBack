using BlogCoreBack.Application.DTOs.Creacion;

namespace BlogCoreBack.Application.Interfaces
{
    public interface IPublicacionService
    {
        Task<IEnumerable<PublicacionResponseDto>> GetAllAsync();
        Task<PublicacionResponseDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(PublicacionCreateDto dto);
        Task<bool> UpdateAsync(PublicacionEditDto dto);
        Task<bool> DeleteAsync(int id);
        Task RegistrarVistaAsync(int publicacionId, int? usuarioId = null);
        Task<int> ObtenerTotalVistasAsync(int publicacionId);
    }
}
