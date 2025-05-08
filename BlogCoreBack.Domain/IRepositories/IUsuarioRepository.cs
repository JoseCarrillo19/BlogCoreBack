using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface IUsuarioRepository
    {
        Task<bool> EmailExisteAsync(string email);
        Task RegistrarUsuarioAsync(Usuario usuario);
        Task<Usuario?> ObtenerPorEmailAsync(string email);
    }
}
