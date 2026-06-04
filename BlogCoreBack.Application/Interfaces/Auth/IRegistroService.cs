using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Auth;

namespace BlogCoreBack.Application.Interfaces.Auth;

public interface IRegistroService
{
	Task RegistrarAsync(RegisterDTO request);
}
