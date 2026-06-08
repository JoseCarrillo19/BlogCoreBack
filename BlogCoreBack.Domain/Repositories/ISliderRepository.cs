using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.Repositories
{
    public interface ISliderRepository
    {
        Task<IEnumerable<Slider>> GetAllAsync();
        Task<Slider?> GetByIdAsync(int id);
        Task<int> CreateAsync(Slider slider);
        Task<bool> UpdateAsync(Slider slider);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleEstadoAsync(int id, bool nuevoEstado);
        Task<byte[]?> GetImagenAsync(int id);
    }
}
