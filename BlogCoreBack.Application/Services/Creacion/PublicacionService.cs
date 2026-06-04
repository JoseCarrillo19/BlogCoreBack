using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion;

using BlogCoreBack.Application.Mappings.Creacion;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Creacion;
namespace BlogCoreBack.Application.Services.Creacion;

public class PublicacionService : IPublicacionService
{
	private readonly IPublicacionRepository _repo;

	private readonly ICategoriaRepository _categoriaRepository;

	public PublicacionService(IPublicacionRepository repo, ICategoriaRepository categoriaRepository)
	{
		_repo = repo;
		_categoriaRepository = categoriaRepository;
	}

	public async Task<IEnumerable<PublicacionResponseDto>> GetAllAsync()
	{
		return (await _repo.GetAllAsync()).Select(PublicacionMapper.ToResponseDto);
	}

	public async Task<PublicacionResponseDto?> GetByIdAsync(int id)
	{
		Publicacion p = await _repo.GetByIdAsync(id);
		if (p == null)
		{
			return null;
		}
		return PublicacionMapper.ToResponseDto(p);
	}

	public async Task<int> CreateAsync(PublicacionCreateDto dto)
	{
		byte[] imagenBytes = null;
		byte[] documentoBytes = null;
		if (dto.Imagen != null)
		{
			using MemoryStream ms = new MemoryStream();
			await dto.Imagen.CopyToAsync(ms);
			imagenBytes = ms.ToArray();
		}
		if (dto.DocumentoPdf != null)
		{
			using MemoryStream ms2 = new MemoryStream();
			await dto.DocumentoPdf.CopyToAsync(ms2);
			documentoBytes = ms2.ToArray();
		}
		Publicacion entity = new Publicacion
		{
			TituloCorto = dto.TituloCorto,
			TituloLargo = dto.TituloLargo,
			DescripcionCorta = dto.DescripcionCorta,
			DescripcionLarga = dto.DescripcionLarga,
			VideoYoutubeUrl = dto.VideoYoutubeUrl,
			CategoriaId = dto.CategoriaId,
			Imagen = imagenBytes,
			DocumentoPdf = documentoBytes,
			CreadoPor = dto.CreadoPor,
			FechaCreacion = DateTime.UtcNow
		};
		return await _repo.CreateAsync(entity);
	}

	public async Task<bool> UpdateAsync(PublicacionEditDto dto)
	{
		byte[] imagenBytes = null;
		byte[] documentoBytes = null;
		if (dto.Imagen != null)
		{
			using MemoryStream ms = new MemoryStream();
			await dto.Imagen.CopyToAsync(ms);
			imagenBytes = ms.ToArray();
		}
		if (dto.DocumentoPdf != null)
		{
			using MemoryStream ms2 = new MemoryStream();
			await dto.DocumentoPdf.CopyToAsync(ms2);
			documentoBytes = ms2.ToArray();
		}
		Publicacion p = await _repo.GetByIdAsync(dto.Id);
		Publicacion entity = new Publicacion
		{
			Id = dto.Id,
			TituloCorto = dto.TituloCorto,
			TituloLargo = dto.TituloLargo,
			DescripcionCorta = dto.DescripcionCorta,
			DescripcionLarga = dto.DescripcionLarga,
			VideoYoutubeUrl = dto.VideoYoutubeUrl,
			CategoriaId = dto.CategoriaId,
			Imagen = imagenBytes,
			CreadoPor = p.CreadoPor,
			DocumentoPdf = documentoBytes,
			ModificadoPor = dto.ModificadoPor,
			FechaModificacion = DateTime.UtcNow
		};
		return await _repo.UpdateAsync(entity);
	}

	public async Task<bool> DeleteAsync(int id)
	{
		return await _repo.DeleteAsync(id);
	}

	public async Task RegistrarVistaAsync(int publicacionId, int? usuarioId = null)
	{
		VistaPublicacion vista = new VistaPublicacion
		{
			PublicacionId = publicacionId,
			UsuarioId = usuarioId
		};
		await _repo.RegistrarVistaAsync(vista);
	}

	public async Task<int> ObtenerTotalVistasAsync(int publicacionId)
	{
		return await _repo.ObtenerTotalVistasAsync(publicacionId);
	}
}
