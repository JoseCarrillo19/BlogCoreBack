using BlogCoreBack.Domain.IRepositories;
using BlogCoreBack.Infrastructure.Datos;
using BlogCoreBack.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlogCoreBack.Infrastructure.IoC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IUsuarioControlRepository, UsuarioControlRepository>();

            services.AddScoped<IAnuncioRepository, AnuncioRepository>();
            services.AddScoped<IEventoRepository, EventoRepository>();
            services.AddScoped<IPublicacionRepository, PublicacionRepository>();
            services.AddScoped<ISliderRepository, SliderRepository>();
            services.AddScoped<IVersiculoRepository, VersiculoRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();

            services.AddScoped<ICursoRepository, CursoRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<ICursoProgresoRepository, CursoProgresoRepository>();
            services.AddScoped<IReaccionRepository, ReaccionRepository>();
            services.AddScoped<IComentarioRepository, ComentarioRepository>();



            return services;
        }
    }
}
