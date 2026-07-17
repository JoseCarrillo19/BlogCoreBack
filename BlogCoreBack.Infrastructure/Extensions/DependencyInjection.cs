using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using BlogCoreBack.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlogCoreBack.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? configuration["DATABASE_URL"];

        // Render a veces entrega URI postgres://...; Npgsql la acepta directamente.
        if (!string.IsNullOrWhiteSpace(connectionString)
            && connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase))
        {
            connectionString = "postgresql://" + connectionString["postgres://".Length..];
        }

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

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
        services.AddScoped<IPlatformRepository, PlatformRepository>();
        services.AddScoped<IMuralRepository, MuralRepository>();
        services.AddScoped<IOracionRepository, OracionRepository>();

        return services;
    }
}
