using BlogCoreBack.Application.DTOs.Creacion;

namespace BlogCoreBack.Application.Interfaces
{
    public interface IAnuncioService
    {
        Task<IEnumerable<AnuncioResponseDto>> GetAllAsync();
        Task<AnuncioResponseDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(AnuncioCreateDto dto);
        Task<bool> UpdateAsync(AnuncioEditDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
