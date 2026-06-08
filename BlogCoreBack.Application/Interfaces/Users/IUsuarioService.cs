using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.User;

namespace BlogCoreBack.Application.Interfaces.Users;

public interface IUsuarioService
{
	Task<IEnumerable<UsuarioResponseDto>> GetAllAsync();

	Task<UsuarioResponseDto?> GetByIdAsync(int id);

	Task<int> CreateAsync(UsuarioCreateDto dto);

	Task<bool> UpdateAsync(UsuarioEditDto dto);

	Task<bool> UpdateEstadoAsync(UsuarioUpdateEstadoDto dto);

	Task<IEnumerable<RolResponseDto>> GetRolesAsync();

	Task<IEnumerable<UsuarioResponseDto>> GetPendientesRevisionAsync();

	Task<bool> RevisarRegistroAsync(UsuarioRevisarDto dto);
}
