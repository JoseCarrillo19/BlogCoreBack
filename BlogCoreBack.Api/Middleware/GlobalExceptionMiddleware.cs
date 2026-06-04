using System.Net;
using System.Text.Json;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Middleware;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no controlado en {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await WriteProblemDetailsAsync(context, ex);
        }
    }

    private static Task WriteProblemDetailsAsync(HttpContext context, Exception ex)
    {
        var (status, title, detail, extensions) = MapException(context, ex);

        var problem = new ProblemDetails
        {
            Status = (int)status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        if (extensions is not null)
            problem.Extensions["errors"] = extensions;

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)status;

        return context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }

    private static (HttpStatusCode Status, string Title, string Detail, object? Extensions) MapException(
        HttpContext context, Exception ex)
    {
        var isDev = context.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment();

        return ex switch
        {
            ApplicationValidationException validation => (
                HttpStatusCode.BadRequest,
                "Validación fallida",
                validation.Message,
                validation.Errors),

            NotFoundException notFound => (
                HttpStatusCode.NotFound,
                "Recurso no encontrado",
                notFound.Message,
                null),

            ConflictException conflict => (
                HttpStatusCode.Conflict,
                "Conflicto",
                conflict.Message,
                null),

            ForbiddenException forbidden => (
                HttpStatusCode.Forbidden,
                "Acceso denegado",
                forbidden.Message,
                null),

            UnauthorizedException unauthorized => (
                HttpStatusCode.Unauthorized,
                "No autorizado",
                unauthorized.Message,
                null),

            BusinessRuleException business => (
                HttpStatusCode.BadRequest,
                "Regla de negocio",
                business.Message,
                null),

            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "No autorizado",
                "No tiene permiso para acceder a este recurso.",
                null),

            ArgumentException arg => (
                HttpStatusCode.BadRequest,
                "Solicitud inválida",
                isDev ? arg.Message : "La solicitud contiene datos inválidos.",
                null),

            _ => (
                HttpStatusCode.InternalServerError,
                "Error interno del servidor",
                isDev ? ex.Message : "Ocurrió un error al procesar la solicitud.",
                null)
        };
    }
}
