using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories
{
    public class UsuarioRepository(ApplicationDbContext context) : IUsuarioRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<bool> EmailExisteAsync(string email)
        {
            return await _context.Usuarios.AnyAsync(u => u.Email == email);
        }

        public async Task RegistrarUsuarioAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task<Usuario?> ObtenerPorEmailAsync(string email)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<int> ObtenerRolIdPorNombreAsync(string nombreRol)
        {
            var rol = await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Nombre.ToLower() == nombreRol.ToLower())
                ?? throw new InvalidOperationException($"Rol '{nombreRol}' no configurado en la base de datos.");

            return rol.Id;
        }
    }
}
