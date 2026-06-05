using BlogCoreBack.Domain.Constants;
using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Domain.Models;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class CursoProgresoRepository : ICursoProgresoRepository
    {
        private readonly ApplicationDbContext _context;

        public CursoProgresoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExisteInscripcionAsync(int cursoId, int usuarioId)
            => await _context.CursoProgresoUsuarios.AnyAsync(x => x.CursoId == cursoId && x.UsuarioId == usuarioId);

        public async Task InscribirAsync(CursoProgresoUsuario inscripcion)
            => await _context.CursoProgresoUsuarios.AddAsync(inscripcion);

        public async Task<CursoProgresoUsuario?> ObtenerProgresoAsync(int cursoId, int usuarioId)
            => await _context.CursoProgresoUsuarios.FirstOrDefaultAsync(x => x.CursoId == cursoId && x.UsuarioId == usuarioId);

        public async Task<IEnumerable<Curso>> ObtenerCursosAsync(int usuarioId, bool soloCompletados)
        {
            IQueryable<CursoProgresoUsuario> query = _context.CursoProgresoUsuarios
                .Include(x => x.Curso)
                    .ThenInclude(c => c.CursoProgresoUsuarios)
                .Where(x => x.UsuarioId == usuarioId);

            if (soloCompletados)
            {
                query = query
                    .Where(x => x.Estado == "Completado")
                    .OrderByDescending(x => x.FechaFinalizacion ?? x.FechaInicio);
            }
            else
            {
                query = query
                    .Where(x => x.Estado != "Completado")
                    .OrderByDescending(x => x.FechaInicio);
            }

            var inscripciones = await query.ToListAsync();
            return inscripciones.Select(x => x.Curso);
        }


        public async Task<List<Curso>> GetCursosDisponiblesParaUsuarioAsync(int usuarioId)
        {
            var cursosInscritos = await _context.CursoProgresoUsuarios
                .Where(x => x.UsuarioId == usuarioId)
                .Select(x => x.CursoId)
                .ToListAsync();

            return await _context.Cursos
                .Where(c => !cursosInscritos.Contains(c.Id))
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();
        }


        public async Task<int> ObtenerTotalLeccionesAsync(int cursoId)
            => await _context.Lecciones.CountAsync(l => l.Modulo.CursoId == cursoId);

        public async Task<int> ContarLeccionesCompletadasAsync(int cursoId, int usuarioId)
            => await _context.CursoLeccionesCompletadas
                .CountAsync(x => x.CursoId == cursoId && x.UsuarioId == usuarioId);

        public async Task<List<int>> ObtenerIdsLeccionesCompletadasAsync(int cursoId, int usuarioId)
            => await _context.CursoLeccionesCompletadas
                .Where(x => x.CursoId == cursoId && x.UsuarioId == usuarioId)
                .Select(x => x.LeccionId)
                .ToListAsync();

        public async Task RegistrarLeccionCompletadaAsync(int usuarioId, int cursoId, int leccionId)
        {
            var existe = await _context.CursoLeccionesCompletadas.AnyAsync(x =>
                x.UsuarioId == usuarioId && x.CursoId == cursoId && x.LeccionId == leccionId);

            if (existe)
                return;

            await _context.CursoLeccionesCompletadas.AddAsync(new CursoLeccionCompletada
            {
                UsuarioId = usuarioId,
                CursoId = cursoId,
                LeccionId = leccionId,
                FechaCompletada = DateTime.UtcNow
            });
        }

        public async Task<int?> ObtenerModuloIdPorLeccionAsync(int leccionId)
            => await _context.Lecciones
                .Where(l => l.Id == leccionId)
                .Select(l => (int?)l.ModuloId)
                .FirstOrDefaultAsync();

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task<Curso?> ObtenerCursoCompletoParaUsuarioAsync(int cursoId, int usuarioId)
        {
            var estaInscrito = await _context.CursoProgresoUsuarios
                .AnyAsync(x => x.CursoId == cursoId && x.UsuarioId == usuarioId);

            if (!estaInscrito) return null;

            return await _context.Cursos
                .AsSplitQuery()
                .Include(c => c.Modulos)
                    .ThenInclude(m => m.Lecciones)
                        .ThenInclude(l => l.Preguntas)
                            .ThenInclude(p => p.Opciones)
                .FirstOrDefaultAsync(c => c.Id == cursoId);
        }

        public void Update(CursoProgresoUsuario progreso)
        {
            _context.CursoProgresoUsuarios.Update(progreso);
        }

        public async Task<int> ObtenerTotalPreguntasAsync(int cursoId)
            => await _context.Preguntas
                .CountAsync(p => p.Leccion.Modulo.CursoId == cursoId);

        public async Task<bool> ExisteInsigniaAsync(int usuarioId, int cursoId, string tipo)
            => await _context.UsuarioInsigniasCurso.AnyAsync(x =>
                x.UsuarioId == usuarioId && x.CursoId == cursoId && x.Tipo == tipo);

        public async Task RegistrarInsigniaAsync(UsuarioInsigniaCurso insignia)
            => await _context.UsuarioInsigniasCurso.AddAsync(insignia);

        public async Task<List<UsuarioInsigniaCurso>> ObtenerInsigniasUsuarioAsync(int usuarioId)
            => await _context.UsuarioInsigniasCurso
                .Include(x => x.Curso)
                .Where(x => x.UsuarioId == usuarioId)
                .OrderByDescending(x => x.FechaObtencida)
                .ToListAsync();

        public async Task<List<CursoProgresoUsuario>> ObtenerCursosCompletadosAsync(int usuarioId)
            => await _context.CursoProgresoUsuarios
                .Include(x => x.Curso)
                .Where(x => x.UsuarioId == usuarioId && x.Estado == "Completado")
                .OrderByDescending(x => x.FechaFinalizacion ?? x.FechaInicio)
                .ToListAsync();

        public async Task<(List<CursoProgresoUsuario> Items, int Total)> ObtenerCursosCompletadosPaginadosAsync(
            int usuarioId, int pagina, int tamanoPagina)
        {
            var query = _context.CursoProgresoUsuarios
                .Include(x => x.Curso)
                .Where(x => x.UsuarioId == usuarioId && x.Estado == "Completado");

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.FechaFinalizacion ?? x.FechaInicio)
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return (items, total);
        }

        public async Task<List<RankingUsuarioDatos>> ObtenerDatosRankingAsync()
        {
            var usuariosConProgreso = await _context.Usuarios
                .Where(u => _context.CursoProgresoUsuarios.Any(p => p.UsuarioId == u.Id)
                    || _context.UsuarioInsigniasCurso.Any(i => i.UsuarioId == u.Id))
                .Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    TieneFotoPerfil = u.FotoPerfil != null && u.FotoPerfil.Length > 0
                })
                .ToListAsync();

            var completados = await _context.CursoProgresoUsuarios
                .Where(p => p.Estado == "Completado"
                    && p.CalificacionFinal >= CursoRules.CalificacionMinimaCompletar)
                .GroupBy(p => p.UsuarioId)
                .Select(g => new
                {
                    UsuarioId = g.Key,
                    Count = g.Count(),
                    Suma = g.Sum(p => p.CalificacionFinal ?? 0)
                })
                .ToListAsync();

            var insignias = await _context.UsuarioInsigniasCurso
                .GroupBy(i => i.UsuarioId)
                .Select(g => new { UsuarioId = g.Key, Count = g.Count() })
                .ToListAsync();

            var completadosDict = completados.ToDictionary(x => x.UsuarioId);
            var insigniasDict = insignias.ToDictionary(x => x.UsuarioId);

            return usuariosConProgreso.Select(u =>
            {
                completadosDict.TryGetValue(u.Id, out var c);
                insigniasDict.TryGetValue(u.Id, out var i);
                return new RankingUsuarioDatos
                {
                    UsuarioId = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    CursosCompletados = c?.Count ?? 0,
                    TotalInsignias = i?.Count ?? 0,
                    SumaCalificacionesCursos = (double)(c?.Suma ?? 0),
                    TieneFotoPerfil = u.TieneFotoPerfil
                };
            }).ToList();
        }

        public async Task<Curso?> ObtenerCursoResumenAsync(int cursoId)
            => await _context.Cursos.AsNoTracking().FirstOrDefaultAsync(c => c.Id == cursoId);

        public async Task<string?> ObtenerNombreUsuarioAsync(int usuarioId)
        {
            var u = await _context.Usuarios.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == usuarioId);
            return u is null ? null : $"{u.FirstName} {u.LastName}".Trim();
        }

    }

}
