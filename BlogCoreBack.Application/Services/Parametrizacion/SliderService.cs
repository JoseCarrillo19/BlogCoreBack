using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Parametrizacion.Slider;

using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Parametrizacion;
namespace BlogCoreBack.Application.Services.Parametrizacion;

public class SliderService(ISliderRepository repo) : ISliderService
{
	private readonly ISliderRepository _repo = repo;

	public async Task<IEnumerable<SliderResponseDto>> GetAllAsync()
	{
		return (await repo.GetAllAsync()).Select((Slider s) => new SliderResponseDto
		{
			Id = s.Id,
			Nombre = s.Nombre,
			Descripcion = s.Descripcion,
			Imagen = ((s.Imagen != null) ? ("data:image/png;base64," + Convert.ToBase64String(s.Imagen)) : null),
			Estado = s.Estado,
			Fecha = s.Fecha,
			CreadoPor = s.CreadoPor,
			ModificadoPor = s.ModificadoPor
		});
	}

	public async Task<SliderResponseDto?> GetByIdAsync(int id)
	{
		Slider s = await repo.GetByIdAsync(id);
		if (s == null)
		{
			return null;
		}
		return new SliderResponseDto
		{
			Id = s.Id,
			Nombre = s.Nombre,
			Descripcion = s.Descripcion,
			Imagen = ((s.Imagen != null) ? ("data:image/png;base64," + Convert.ToBase64String(s.Imagen)) : null),
			Estado = s.Estado,
			Fecha = s.Fecha,
			CreadoPor = s.CreadoPor,
			ModificadoPor = s.ModificadoPor
		};
	}

	public async Task<int> CreateAsync(SliderCreateDto dto)
	{
		byte[] imagenBytes = null;
		if (dto.Imagen != null)
		{
			using MemoryStream ms = new MemoryStream();
			await dto.Imagen.CopyToAsync(ms);
			imagenBytes = ms.ToArray();
		}
		Slider slider = new Slider
		{
			Nombre = dto.Nombre,
			Descripcion = dto.Descripcion,
			Imagen = imagenBytes,
			Estado = dto.Estado,
			Fecha = dto.Fecha,
			CreadoPor = dto.CreadoPor
		};
		return await repo.CreateAsync(slider);
	}

	public async Task<bool> UpdateAsync(SliderEditDto dto)
	{
		Slider? existing = await repo.GetByIdAsync(dto.Id);
		if (existing is null)
			return false;

		byte[]? imagenBytes = existing.Imagen;
		if (dto.Imagen is not null)
		{
			using MemoryStream ms = new MemoryStream();
			await dto.Imagen.CopyToAsync(ms);
			imagenBytes = ms.ToArray();
		}

		Slider slider = new Slider
		{
			Id = dto.Id,
			Nombre = dto.Nombre,
			Descripcion = dto.Descripcion,
			Imagen = imagenBytes,
			Estado = existing.Estado,
			CreadoPor = existing.CreadoPor,
			Fecha = DateTime.UtcNow,
			ModificadoPor = dto.ModificadoPor
		};
		return await repo.UpdateAsync(slider);
	}

	public async Task<bool> DeleteAsync(int id)
	{
		return await repo.DeleteAsync(id);
	}

	public async Task<bool> ToggleEstadoAsync(SliderToggleEstadoDto dto)
	{
		return await repo.ToggleEstadoAsync(dto.Id, dto.Estado);
	}
}
