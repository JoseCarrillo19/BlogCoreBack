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
			Imagen = null,
			TieneImagen = s.Imagen != null && s.Imagen.Length > 0,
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
			Imagen = null,
			TieneImagen = s.Imagen != null && s.Imagen.Length > 0,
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

	public async Task<(byte[] Data, string ContentType)?> GetImagenAsync(int id)
	{
		var imagen = await repo.GetImagenAsync(id);
		if (imagen is null || imagen.Length == 0)
			return null;

		return (imagen, ResolveContentType(imagen));
	}

	private static string ResolveContentType(byte[] imagen)
	{
		if (imagen.Length >= 3 && imagen[0] == 0xFF && imagen[1] == 0xD8 && imagen[2] == 0xFF)
			return "image/jpeg";

		if (imagen.Length >= 8
			&& imagen[0] == 0x89 && imagen[1] == 0x50 && imagen[2] == 0x4E && imagen[3] == 0x47)
			return "image/png";

		if (imagen.Length >= 12
			&& imagen[4] == 0x66 && imagen[5] == 0x74 && imagen[6] == 0x79 && imagen[7] == 0x70)
		{
			var brand = System.Text.Encoding.ASCII.GetString(imagen, 8, 4);
			if (brand.StartsWith("avif", StringComparison.Ordinal) || brand.StartsWith("avis", StringComparison.Ordinal))
				return "image/avif";
			if (brand.StartsWith("webp", StringComparison.Ordinal))
				return "image/webp";
		}

		return "application/octet-stream";
	}
}
