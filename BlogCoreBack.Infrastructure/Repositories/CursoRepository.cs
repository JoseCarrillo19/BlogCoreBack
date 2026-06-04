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

    }

}
