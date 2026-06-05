using BlogCoreBack.Application.Validators.Auth;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Application.Interfaces.Admin;
using BlogCoreBack.Application.Interfaces.Auth;
using BlogCoreBack.Application.Interfaces.Creacion;
using BlogCoreBack.Application.Interfaces.Parametrizacion;
using BlogCoreBack.Application.Interfaces.Users;
using BlogCoreBack.Application.Services;
using BlogCoreBack.Application.Services.Admin;
using BlogCoreBack.Application.Services.Auth;
using BlogCoreBack.Application.Services.Creacion;
using BlogCoreBack.Application.Services.Parametrizacion;
using BlogCoreBack.Application.Services.Users;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Common.Security;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BlogCoreBack.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPasswordDecryptor, AesPasswordDecryptor>();

        services.AddScoped<IRegistroService, RegistroService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IPerfilService, PerfilService>();

        services.AddScoped<IAnuncioService, AnuncioService>();
        services.AddScoped<IEventoService, EventoService>();
        services.AddScoped<IPublicacionService, PublicacionService>();
        services.AddScoped<ISliderService, SliderService>();
        services.AddScoped<IVersiculoService, VersiculoService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<ICursoService, CursoService>();
        services.AddScoped<ICursoUsuarioService, CursoUsuarioService>();
        services.AddScoped<IRankingService, RankingService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAuditoriaService, AuditoriaService>();
        services.AddScoped<IReaccionService, ReaccionService>();
        services.AddScoped<IComentarioService, ComentarioService>();
        services.AddScoped<IMuralService, MuralService>();
        services.AddScoped<IOracionService, OracionService>();

        services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

        return services;
    }
}
