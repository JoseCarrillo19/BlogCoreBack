using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.Repositories
{
    public interface IUsuarioControlRepository
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario?> GetByEmailAsync(string email);
        Task<int> CreateAsync(Usuario usuario);
        Task<bool> UpdateAsync(Usuario usuario);
        Task<IEnumerable<Rol>> GetRolesAsync();
        Task<IEnumerable<Usuario>> GetPendientesRevisionAsync();
        Task<bool> RevisarRegistroAsync(int id, int rolId, string? modificadoPor);
    }
}
