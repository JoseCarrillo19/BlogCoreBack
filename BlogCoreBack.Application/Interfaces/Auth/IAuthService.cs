using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Auth;

namespace BlogCoreBack.Application.Interfaces.Auth;

public interface IAuthService
{
	Task<LoginResponse> LoginAsync(LoginRequest request);

	Task<TokenResponse> RefrescarTokenAsync(string refreshToken);

	Task<bool> CheckSessionAsync(string accessToken);
}
