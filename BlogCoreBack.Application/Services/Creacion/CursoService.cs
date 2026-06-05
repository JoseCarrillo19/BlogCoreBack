using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.Common.Helpers;
using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Domain.Repositories;
using Newtonsoft.Json;

using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Application.Interfaces.Creacion;
namespace BlogCoreBack.Application.Services.Creacion;

public class CursoService(
	ICursoRepository cursoRepository,
	ICurrentUserService currentUser,
	IAuditoriaService auditoriaService) : ICursoService
{
	private readonly ICursoRepository _cursoRepository = cursoRepository;

	public async Task<int> CrearCursoAsync(CursoCreateDto dto)
	{
		List<ModuloCreateDto> modulos = JsonConvert.DeserializeObject<List<ModuloCreateDto>>(dto.Modulos);
		Curso curso = new Curso
		{
			Titulo = dto.Titulo,
			DescripcionCorta = dto.DescripcionCorta,
			DescripcionLarga = dto.DescripcionLarga,
			VideoIntroUrl = dto.VideoIntroUrl,
			AutorId = currentUser.GetRequiredUserId()
		};
		Curso curso2 = curso;
		curso2.DocumentoPdf = await FileConversionHelper.ToByteArrayAsync(dto.DocumentoPdf);
		Curso curso3 = curso;
		curso3.ImagenDestacada = await FileConversionHelper.ToByteArrayAsync(dto.ImagenDestacada);
		Curso curso4 = curso;
		curso4.Modulos = (await Task.WhenAll(modulos.Select(async delegate(ModuloCreateDto m)
		{
			Modulo modulo = new Modulo
			{
				Titulo = m.Titulo,
				Descripcion = m.Descripcion,
				Orden = m.Orden
			};
			Modulo modulo2 = modulo;
			modulo2.Lecciones = (await Task.WhenAll(m.Lecciones.Select(async delegate(LeccionCreateDto l)
			{
				Leccion leccion = new Leccion
				{
					Titulo = l.Titulo,
					ContenidoHtml = l.ContenidoHtml,
					VideoUrl = l.VideoUrl
				};
				Leccion leccion2 = leccion;
				leccion2.DocumentoAdjunto = await FileConversionHelper.ToByteArrayAsync(l.DocumentoAdjunto);
				leccion.Orden = l.Orden;
				leccion.Preguntas = l.Preguntas.Select((PreguntaCreateDto p) => new Pregunta
				{
					TextoPregunta = p.TextoPregunta,
					Tipo = p.Tipo,
					Orden = p.Orden,
					Opciones = p.Opciones.Select((OpcionPreguntaCreateDto o) => new OpcionPregunta
					{
						TextoOpcion = o.TextoOpcion,
						EsCorrecta = o.EsCorrecta
					}).ToList()
				}).ToList();
				return leccion;
			}))).ToList();
			return modulo;
		}))).ToList();
		Curso curso5 = curso;
		await _cursoRepository.AddAsync(curso5);
		await _cursoRepository.SaveChangesAsync();
		await auditoriaService.RegistrarAsync(
			"Curso", curso5.Id, "Crear",
			currentUser.UserId, currentUser.Email ?? "sistema");
		return curso5.Id;
	}

	public async Task EditarCursoAsync(CursoEditDto dto)
	{
		Curso curso = await _cursoRepository.GetCursoCompletoByIdAsync(dto.Id);
		if (curso == null)
		{
			throw new Exception("Curso no encontrado.");
		}
		curso.Titulo = dto.Titulo;
		curso.DescripcionCorta = dto.DescripcionCorta;
		curso.DescripcionLarga = dto.DescripcionLarga;
		curso.VideoIntroUrl = dto.VideoIntroUrl;
		Curso curso2 = curso;
		curso2.DocumentoPdf = (await FileConversionHelper.ToByteArrayAsync(dto.DocumentoPdf)) ?? curso.DocumentoPdf;
		Curso curso3 = curso;
		curso3.ImagenDestacada = (await FileConversionHelper.ToByteArrayAsync(dto.ImagenDestacada)) ?? curso.ImagenDestacada;
		List<ModuloCreateDto> nuevosModulos = JsonConvert.DeserializeObject<List<ModuloCreateDto>>(dto.Modulos);
		_cursoRepository.RemoveModulosDelCurso(curso);
		Curso curso4 = curso;
		curso4.Modulos = await Task.WhenAll(nuevosModulos.Select(async delegate(ModuloCreateDto m)
		{
			Modulo modulo = new Modulo
			{
				Titulo = m.Titulo,
				Descripcion = m.Descripcion,
				Orden = m.Orden
			};
			Modulo modulo2 = modulo;
			modulo2.Lecciones = (await Task.WhenAll(m.Lecciones.Select(async delegate(LeccionCreateDto l)
			{
				Leccion leccion = new Leccion
				{
					Titulo = l.Titulo,
					ContenidoHtml = l.ContenidoHtml,
					VideoUrl = l.VideoUrl
				};
				Leccion leccion2 = leccion;
				leccion2.DocumentoAdjunto = await FileConversionHelper.ToByteArrayAsync(l.DocumentoAdjunto);
				leccion.Orden = l.Orden;
				leccion.Preguntas = l.Preguntas.Select((PreguntaCreateDto p) => new Pregunta
				{
					TextoPregunta = p.TextoPregunta,
					Tipo = p.Tipo,
					Orden = p.Orden,
					Opciones = p.Opciones.Select((OpcionPreguntaCreateDto o) => new OpcionPregunta
					{
						TextoOpcion = o.TextoOpcion,
						EsCorrecta = o.EsCorrecta
					}).ToList()
				}).ToList();
				return leccion;
			}))).ToList();
			return modulo;
		}));
		curso.Modulos = curso.Modulos.ToList();
		_cursoRepository.Update(curso);
		await _cursoRepository.SaveChangesAsync();
		await auditoriaService.RegistrarAsync(
			"Curso", dto.Id, "Actualizar",
			currentUser.UserId, currentUser.Email ?? "sistema");
	}

	public Task<CursoFormDto?> ObtenerCursoCompletoAsync(int id) =>
		ObtenerCursoParaEdicionAsync(id);

	public async Task<CursoFormDto?> ObtenerCursoParaEdicionAsync(int id)
	{
		Curso curso = await _cursoRepository.GetCursoCompletoByIdAsync(id);
		if (curso == null)
		{
			return null;
		}
		return new CursoFormDto
		{
			Id = curso.Id,
			Titulo = curso.Titulo,
			DescripcionCorta = curso.DescripcionCorta,
			DescripcionLarga = curso.DescripcionLarga,
			VideoIntroUrl = curso.VideoIntroUrl,
			AutorId = curso.AutorId,
			Modulos = (from m in curso.Modulos
				orderby m.Orden
				select new ModuloFormDto
				{
					Titulo = m.Titulo,
					Descripcion = m.Descripcion,
					Orden = m.Orden,
					Lecciones = (from l in m.Lecciones
						orderby l.Orden
						select new LeccionFormDto
						{
							Titulo = l.Titulo,
							ContenidoHtml = l.ContenidoHtml,
							VideoUrl = l.VideoUrl,
							Orden = l.Orden,
							Preguntas = (from p in l.Preguntas
								orderby p.Orden
								select new PreguntaFormDto
								{
									TextoPregunta = p.TextoPregunta,
									Tipo = p.Tipo,
									Orden = p.Orden,
									Opciones = p.Opciones.Select((OpcionPregunta o) => new OpcionPreguntaFormDto
									{
										TextoOpcion = o.TextoOpcion,
										EsCorrecta = o.EsCorrecta
									}).ToList()
								}).ToList()
						}).ToList()
				}).ToList()
		};
	}
}
