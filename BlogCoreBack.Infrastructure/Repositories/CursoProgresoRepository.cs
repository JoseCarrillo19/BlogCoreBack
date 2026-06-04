using BlogCoreBack.Domain.Entities.Curso;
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
            var query = _context.CursoProgresoUsuarios
                .Include(x => x.Curso)
                    .ThenInclude(c => c.CursoProgresoUsuarios) 
                .Where(x => x.UsuarioId == usuarioId);

            if (!soloCompletados)
                query = query.Where(x => x.Estado != "Completado");

            if (soloCompletados)
                query = query.Where(x => x.Estado == "Completado");

            return await query.Select(x => x.Curso).ToListAsync();
        }


        public async Task<List<Curso>> GetCursosDisponiblesParaUsuarioAsync(int usuarioId)
        {
            var cursosInscritos = await _context.CursoProgresoUsuarios
                .Where(x => x.UsuarioId == usuarioId)
                .Select(x => x.CursoId)
                .ToListAsync();

            return await _context.Cursos
                .Where(c => !cursosInscritos.Contains(c.Id))
                .ToListAsync();
        }


        public async Task<int> ObtenerTotalLeccionesAsync(int cursoId)
            => await _context.Lecciones.CountAsync(l => l.Modulo.CursoId == cursoId);

        public async Task<int> ObtenerLeccionesCompletadasAsync(int cursoId, int usuarioId)
            => await _context.CursoProgresoUsuarios
                .Where(x => x.CursoId == cursoId && x.UsuarioId == usuarioId && x.LeccionActualId != null)
                .Select(x => x.LeccionActualId)
                .Distinct()
                .CountAsync();

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task<Curso?> ObtenerCursoCompletoParaUsuarioAsync(int cursoId, int usuarioId)
        {
            var estaInscrito = await _context.CursoProgresoUsuarios
                .AnyAsync(x => x.CursoId == cursoId && x.UsuarioId == usuarioId);

            if (!estaInscrito) return null;

            return await _context.Cursos
                .Include(c => c.Modulos.OrderBy(m => m.Orden))
                    .ThenInclude(m => m.Lecciones.OrderBy(l => l.Orden))
                        .ThenInclude(l => l.Preguntas.OrderBy(p => p.Orden))
                            .ThenInclude(p => p.Opciones)
                .FirstOrDefaultAsync(c => c.Id == cursoId);
        }

        public void Update(CursoProgresoUsuario progreso)
        {
            _context.CursoProgresoUsuarios.Update(progreso);
        }

    }

}
