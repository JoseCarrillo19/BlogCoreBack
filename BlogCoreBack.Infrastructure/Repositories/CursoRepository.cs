using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class CursoRepository : GenericRepository<Curso>, ICursoRepository
    {
        private readonly ApplicationDbContext _context;

        public CursoRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Curso?> GetCursoCompletoByIdAsync(int id)
        {
            return await _context.Cursos
                .Include(c => c.Modulos)
                    .ThenInclude(m => m.Lecciones)
                        .ThenInclude(l => l.Preguntas)
                            .ThenInclude(p => p.Opciones)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public void RemoveModulosDelCurso(Curso curso)
        {
            _context.Modulos.RemoveRange(curso.Modulos);
        }

        public async Task<List<Curso>> GetAllForAdminAsync()
        {
            return await _context.Cursos
                .Include(c => c.Modulos)
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();
        }

        public async Task<int> ContarInscripcionesAsync(int cursoId)
        {
            return await _context.CursoProgresoUsuarios
                .CountAsync(p => p.CursoId == cursoId);
        }

        public async Task<List<CursoProgresoUsuario>> ListarInscritosPorCursoAsync(int cursoId)
        {
            return await _context.CursoProgresoUsuarios
                .AsNoTracking()
                .Include(p => p.Usuario)
                .Where(p => p.CursoId == cursoId)
                .OrderByDescending(p => p.FechaInicio)
                .ToListAsync();
        }

        public async Task<bool> EliminarCursoAsync(int id)
        {
            var curso = await GetCursoCompletoByIdAsync(id);
            if (curso == null)
                return false;

            _context.Cursos.Remove(curso);
            return true;
        }
    }

}
