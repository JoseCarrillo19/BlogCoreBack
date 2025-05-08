using BlogCoreBack.Application.DTOs;

namespace BlogCoreBack.Application.Interfaces
{
    public interface IRegistroService
    {
        Task RegistrarAsync(RegisterDTO request);
    }
}
