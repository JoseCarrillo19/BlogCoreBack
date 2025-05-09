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
    }
}
