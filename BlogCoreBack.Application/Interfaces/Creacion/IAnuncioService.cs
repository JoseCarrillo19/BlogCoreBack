using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion;

namespace BlogCoreBack.Application.Interfaces.Creacion;

public interface IAnuncioService
{
	Task<IEnumerable<AnuncioResponseDto>> GetAllAsync();

	Task<AnuncioResponseDto?> GetByIdAsync(int id);

	Task<int> CreateAsync(AnuncioCreateDto dto);

	Task<bool> UpdateAsync(AnuncioEditDto dto);

	Task<bool> DeleteAsync(int id);
}
