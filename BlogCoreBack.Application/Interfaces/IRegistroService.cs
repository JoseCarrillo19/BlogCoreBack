using BlogCoreBack.Application.DTOs.Auth;

namespace BlogCoreBack.Application.Interfaces
{
    public interface IRegistroService
    {
        Task RegistrarAsync(RegisterDTO request);
    }
}
