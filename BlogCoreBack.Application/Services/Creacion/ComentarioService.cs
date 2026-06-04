using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion.Comentarios;

using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Creacion;
namespace BlogCoreBack.Application.Services.Creacion;

public class ComentarioService(IComentarioRepository comentarioRepo) : IComentarioService
{
	private readonly IComentarioRepository _comentarioRepo = comentarioRepo;

	public async Task<IEnumerable<ComentarioDto>> GetComentariosPorPublicacion(int publicacionId)
	{
		return (await comentarioRepo.GetByPublicacionIdAsync(publicacionId)).Select((Comentario c) => new ComentarioDto
		{
			Id = c.Id,
			Contenido = c.Contenido,
			Autor = c.Usuario?.FirstName + " " + c.Usuario?.LastName,
			UsuarioId = c.UsuarioId,
			FechaCreacion = c.FechaCreacion
		});
	}

	public async Task<ComentarioDto> CrearComentario(CrearComentarioDto dto)
	{
		Comentario comentario = new Comentario
		{
			PublicacionId = dto.PublicacionId,
			UsuarioId = dto.UsuarioId,
			Contenido = dto.Contenido
		};
		Comentario nuevo = await comentarioRepo.AddAsync(comentario);
		return new ComentarioDto
		{
			Id = nuevo.Id,
			Contenido = nuevo.Contenido,
			Autor = nuevo.Usuario?.FirstName + " " + nuevo.Usuario?.LastName,
			FechaCreacion = nuevo.FechaCreacion
		};
	}

	public async Task<bool> EditarComentario(int comentarioId, int usuarioId, string nuevoContenido)
	{
		Comentario comentario = await comentarioRepo.GetByIdAsync(comentarioId);
		if (comentario == null || comentario.UsuarioId != usuarioId)
		{
			return false;
		}
		comentario.Contenido = nuevoContenido;
		comentario.FechaModificacion = DateTime.UtcNow;
		await comentarioRepo.UpdateAsync(comentario);
		return true;
	}

	public async Task<bool> EliminarComentario(int comentarioId, int usuarioId)
	{
		Comentario comentario = await comentarioRepo.GetByIdAsync(comentarioId);
		if (comentario == null || comentario.UsuarioId != usuarioId)
		{
			return false;
		}
		await comentarioRepo.DeleteAsync(comentario);
		return true;
	}
}
