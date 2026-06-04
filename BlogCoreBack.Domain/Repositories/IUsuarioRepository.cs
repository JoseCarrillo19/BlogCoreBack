using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.Repositories
{
    public interface IUsuarioRepository
    {
        Task<bool> EmailExisteAsync(string email);
        Task RegistrarUsuarioAsync(Usuario usuario);
        Task<Usuario?> ObtenerPorEmailAsync(string email);
        Task<int> ObtenerRolIdPorNombreAsync(string nombreRol);
    }
}
