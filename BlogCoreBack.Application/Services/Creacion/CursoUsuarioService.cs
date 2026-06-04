using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Creacion;
namespace BlogCoreBack.Application.Services.Creacion;

public class CursoUsuarioService : ICursoUsuarioService
{
	private readonly ICursoProgresoRepository _cursoProgresoRepository;

	public CursoUsuarioService(ICursoProgresoRepository cursoProgresoRepository)
	{
		_cursoProgresoRepository = cursoProgresoRepository;
	}

	public async Task InscribirseAsync(CursoInscripcionDto dto)
	{
		if (!(await _cursoProgresoRepository.ExisteInscripcionAsync(dto.CursoId, dto.UsuarioId)))
		{
			CursoProgresoUsuario inscripcion = new CursoProgresoUsuario
			{
				CursoId = dto.CursoId,
				UsuarioId = dto.UsuarioId,
				PorcentajeCompletado = 0,
				Estado = "En Progreso",
				FechaInicio = DateTime.UtcNow
			};
			await _cursoProgresoRepository.InscribirAsync(inscripcion);
			await _cursoProgresoRepository.SaveAsync();
		}
	}

	public async Task<List<CursoDisponibleDto>> ObtenerCursosDisponiblesAsync(int usuarioId)
	{
		return (await _cursoProgresoRepository.GetCursosDisponiblesParaUsuarioAsync(usuarioId)).Select((Curso c) => new CursoDisponibleDto
		{
			Id = c.Id,
			Titulo = c.Titulo,
			DescripcionCorta = c.DescripcionCorta,
			ImagenBase64 = ((c.ImagenDestacada != null) ? ("data:image/png;base64," + Convert.ToBase64String(c.ImagenDestacada)) : null)
		}).ToList();
	}

	public async Task<IEnumerable<CursoInscritoDto>> ObtenerCursosInscritosAsync(int usuarioId, bool soloCompletados)
	{
		return (await _cursoProgresoRepository.ObtenerCursosAsync(usuarioId, soloCompletados)).Select((Curso x) => new CursoInscritoDto
		{
			Id = x.Id,
			Titulo = x.Titulo,
			DescripcionCorta = x.DescripcionCorta,
			ImagenBase64 = ((x.ImagenDestacada != null) ? ("data:image/jpeg;base64," + Convert.ToBase64String(x.ImagenDestacada)) : null),
			PorcentajeCompletado = (x.CursoProgresoUsuarios.FirstOrDefault((CursoProgresoUsuario p) => p.UsuarioId == usuarioId)?.PorcentajeCompletado ?? 0),
			Estado = (x.CursoProgresoUsuarios.FirstOrDefault((CursoProgresoUsuario p) => p.UsuarioId == usuarioId)?.Estado ?? "Desconocido")
		});
	}

	public async Task MarcarLeccionComoVistaAsync(CursoProgresoLeccionDto dto)
	{
		CursoProgresoUsuario progreso = await _cursoProgresoRepository.ObtenerProgresoAsync(dto.CursoId, dto.UsuarioId);
		if (progreso == null)
		{
			throw new Exception("No está inscrito en este curso");
		}
		progreso.LeccionActualId = dto.LeccionId;
		int totalLecciones = await _cursoProgresoRepository.ObtenerTotalLeccionesAsync(dto.CursoId);
		progreso.PorcentajeCompletado = (int)Math.Round((double)(await _cursoProgresoRepository.ObtenerLeccionesCompletadasAsync(dto.CursoId, dto.UsuarioId) * 100) / (double)totalLecciones);
		_cursoProgresoRepository.Update(progreso);
		await _cursoProgresoRepository.SaveAsync();
	}

	public async Task FinalizarCursoAsync(CursoFinalizacionDto dto)
	{
		CursoProgresoUsuario progreso = await _cursoProgresoRepository.ObtenerProgresoAsync(dto.CursoId, dto.UsuarioId);
		if (progreso == null)
		{
			throw new Exception("No está inscrito en este curso");
		}
		progreso.Estado = "Completado";
		progreso.FechaFinalizacion = DateTime.UtcNow;
		progreso.CalificacionFinal = dto.CalificacionFinal.GetValueOrDefault();
		progreso.PorcentajeCompletado = 100;
		_cursoProgresoRepository.Update(progreso);
		await _cursoProgresoRepository.SaveAsync();
	}

	public async Task<int> ObtenerPorcentajeProgresoAsync(int cursoId, int usuarioId)
	{
		return (await _cursoProgresoRepository.ObtenerProgresoAsync(cursoId, usuarioId))?.PorcentajeCompletado ?? 0;
	}

	public async Task<CursoUsuarioDetalleDto?> ObtenerCursoParaUsuarioAsync(int cursoId, int usuarioId)
	{
		Curso curso = await _cursoProgresoRepository.ObtenerCursoCompletoParaUsuarioAsync(cursoId, usuarioId);
		if (curso == null)
		{
			return null;
		}
		return new CursoUsuarioDetalleDto
		{
			Id = curso.Id,
			Titulo = curso.Titulo,
			DescripcionLarga = curso.DescripcionLarga,
			VideoIntroUrl = curso.VideoIntroUrl,
			ImagenBase64 = ((curso.ImagenDestacada != null) ? ("data:image/png;base64," + Convert.ToBase64String(curso.ImagenDestacada)) : null),
			Modulos = (from m in curso.Modulos
				orderby m.Orden
				select new ModuloUsuarioDto
				{
					Titulo = m.Titulo,
					Descripcion = m.Descripcion,
					Lecciones = (from l in m.Lecciones
						orderby l.Orden
						select new LeccionUsuarioDto
						{
							Id = l.Id,
							Titulo = l.Titulo,
							ContenidoHtml = l.ContenidoHtml,
							VideoUrl = l.VideoUrl,
							Preguntas = (from p in l.Preguntas
								orderby p.Orden
								select new PreguntaUsuarioDto
								{
									TextoPregunta = p.TextoPregunta,
									Tipo = p.Tipo,
									Opciones = p.Opciones.Select((OpcionPregunta o) => new OpcionPreguntaUsuarioDto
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
