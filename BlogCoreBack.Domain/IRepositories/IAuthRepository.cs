using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface IAuthRepository
    {
        Task<Usuario?> GetByEmailAsync(string email);
        Task<Usuario?> GetByIdAsync(int id); 
        Task SaveRefreshTokenAsync(int userId, string refreshToken, DateTime expiration);
        Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken);
        Task InvalidateRefreshTokenAsync(string refreshToken);
        Task<IEnumerable<RefreshToken>> ObtenerTokensActivosPorUsuarioAsync(int userId);
        Task InvalidarTokensExceptoAsync(int userId, string tokenActivo);
    }
}
