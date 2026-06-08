using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Parametrizacion.Slider;

namespace BlogCoreBack.Application.Interfaces.Parametrizacion;

public interface ISliderService
{
	Task<IEnumerable<SliderResponseDto>> GetAllAsync();

	Task<SliderResponseDto?> GetByIdAsync(int id);

	Task<int> CreateAsync(SliderCreateDto dto);

	Task<bool> UpdateAsync(SliderEditDto dto);

	Task<bool> DeleteAsync(int id);

	Task<bool> ToggleEstadoAsync(SliderToggleEstadoDto dto);

	Task<(byte[] Data, string ContentType)?> GetImagenAsync(int id);
}
