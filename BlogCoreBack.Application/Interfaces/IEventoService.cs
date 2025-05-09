using BlogCoreBack.Application.DTOs.Creacion;

namespace BlogCoreBack.Application.Interfaces
{
    public interface IEventoService
    {
        Task<IEnumerable<EventoResponseDto>> GetAllAsync();
        Task<EventoResponseDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(EventoCreateDto dto);
        Task<bool> UpdateAsync(EventoEditDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<EventoResponseDto>> GetByFechaAsync(DateTime fecha);
    }
}
