using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BlogCoreBack.Application.IoC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IRegistroService, RegistroService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUsuarioService, UsuarioService>();

            services.AddScoped<IAnuncioService, AnuncioService>();
            services.AddScoped<IEventoService, EventoService>();
            services.AddScoped<IPublicacionService, PublicacionService>();
            services.AddScoped<ISliderService, SliderService>();
            services.AddScoped<IVersiculoService, VersiculoService>();
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<ICursoService, CursoService>();
            services.AddScoped<ICursoUsuarioService, CursoUsuarioService>();
            services.AddScoped<IReaccionService, ReaccionService>();
            services.AddScoped<IComentarioService, ComentarioService>();

            return services;
        }
    }
}
