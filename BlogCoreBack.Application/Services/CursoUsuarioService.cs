using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Domain.IRepositories;


namespace BlogCoreBack.Application.Services
{
    public class CursoUsuarioService : ICursoUsuarioService
    {
        private readonly ICursoProgresoRepository _cursoProgresoRepository;

        public CursoUsuarioService(ICursoProgresoRepository cursoProgresoRepository)
        {
            _cursoProgresoRepository = cursoProgresoRepository;
        }

        public async Task InscribirseAsync(CursoInscripcionDto dto)
        {
            var yaExiste = await _cursoProgresoRepository.ExisteInscripcionAsync(dto.CursoId, dto.UsuarioId);
            if (yaExiste) return;

            var inscripcion = new CursoProgresoUsuario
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

        public async Task<List<CursoDisponibleDto>> ObtenerCursosDisponiblesAsync(int usuarioId)
        {
            var cursos = await _cursoProgresoRepository.GetCursosDisponiblesParaUsuarioAsync(usuarioId);

            return cursos.Select(c => new CursoDisponibleDto
            {
                Id = c.Id,
                Titulo = c.Titulo,
                DescripcionCorta = c.DescripcionCorta,
                ImagenBase64 = c.ImagenDestacada != null
                    ? $"data:image/png;base64,{Convert.ToBase64String(c.ImagenDestacada)}"
                    : null
            }).ToList();
        }



        public async Task<IEnumerable<CursoInscritoDto>> ObtenerCursosInscritosAsync(int usuarioId, bool soloCompletados)
        {
            var cursos = await _cursoProgresoRepository.ObtenerCursosAsync(usuarioId, soloCompletados);

            return cursos.Select(x => new CursoInscritoDto
            {
                Id = x.Id,
                Titulo = x.Titulo,
                DescripcionCorta = x.DescripcionCorta,
                ImagenBase64 = x.ImagenDestacada != null
                    ? $"data:image/jpeg;base64,{Convert.ToBase64String(x.ImagenDestacada)}"
                    : null,
                PorcentajeCompletado = x.CursoProgresoUsuarios
                    .FirstOrDefault(p => p.UsuarioId == usuarioId)?.PorcentajeCompletado ?? 0,
                Estado = x.CursoProgresoUsuarios
                    .FirstOrDefault(p => p.UsuarioId == usuarioId)?.Estado ?? "Desconocido"
            });
        }


        public async Task MarcarLeccionComoVistaAsync(CursoProgresoLeccionDto dto)
        {
            var progreso = await _cursoProgresoRepository.ObtenerProgresoAsync(dto.CursoId, dto.UsuarioId);
            if (progreso == null)
                throw new Exception("No está inscrito en este curso");

            progreso.LeccionActualId = dto.LeccionId;

            var totalLecciones = await _cursoProgresoRepository.ObtenerTotalLeccionesAsync(dto.CursoId);
            var completadas = await _cursoProgresoRepository.ObtenerLeccionesCompletadasAsync(dto.CursoId, dto.UsuarioId);

            progreso.PorcentajeCompletado = (int)Math.Round((double)(completadas * 100) / totalLecciones);

            _cursoProgresoRepository.Update(progreso);
            await _cursoProgresoRepository.SaveAsync();
        }

        public async Task FinalizarCursoAsync(CursoFinalizacionDto dto)
        {
            var progreso = await _cursoProgresoRepository.ObtenerProgresoAsync(dto.CursoId, dto.UsuarioId);
            if (progreso == null)
                throw new Exception("No está inscrito en este curso");

            progreso.Estado = "Completado";
            progreso.FechaFinalizacion = DateTime.UtcNow;
            progreso.CalificacionFinal = dto.CalificacionFinal ?? 0;
            progreso.PorcentajeCompletado = 100;

            _cursoProgresoRepository.Update(progreso);

            await _cursoProgresoRepository.SaveAsync();
        }

        public async Task<int> ObtenerPorcentajeProgresoAsync(int cursoId, int usuarioId)
        {
            var progreso = await _cursoProgresoRepository.ObtenerProgresoAsync(cursoId, usuarioId);
            return progreso?.PorcentajeCompletado ?? 0;
        }

        public async Task<CursoUsuarioDetalleDto?> ObtenerCursoParaUsuarioAsync(int cursoId, int usuarioId)
        {
            var curso = await _cursoProgresoRepository.ObtenerCursoCompletoParaUsuarioAsync(cursoId, usuarioId);
            if (curso == null) return null;

            return new CursoUsuarioDetalleDto
            {
                Id = curso.Id,
                Titulo = curso.Titulo,
                DescripcionLarga = curso.DescripcionLarga,
                VideoIntroUrl = curso.VideoIntroUrl,
                ImagenBase64 = curso.ImagenDestacada != null
                    ? $"data:image/png;base64,{Convert.ToBase64String(curso.ImagenDestacada)}"
                    : null,
                Modulos = curso.Modulos
                    .OrderBy(m => m.Orden)
                    .Select(m => new ModuloUsuarioDto
                    {
                        Titulo = m.Titulo,
                        Descripcion = m.Descripcion,
                        Lecciones = m.Lecciones
                            .OrderBy(l => l.Orden)
                            .Select(l => new LeccionUsuarioDto
                            {
                                Id = l.Id,
                                Titulo = l.Titulo,
                                ContenidoHtml = l.ContenidoHtml,
                                VideoUrl = l.VideoUrl,
                                Preguntas = l.Preguntas
                                    .OrderBy(p => p.Orden)
                                    .Select(p => new PreguntaUsuarioDto
                                    {
                                        TextoPregunta = p.TextoPregunta,
                                        Tipo = p.Tipo,
                                        Opciones = p.Opciones.Select(o => new OpcionPreguntaUsuarioDto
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
}
