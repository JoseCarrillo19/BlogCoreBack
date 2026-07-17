using BlogCoreBack.Api.Middleware;

namespace BlogCoreBack.Api.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseBlogCorePipeline(this WebApplication app)
    {
        app.UseForwardedHeaders();
        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "BlogCoreBack API v1");
                options.RoutePrefix = "swagger";
            });
        }

        // En Render el TLS termina en el proxy; no forzar redirect HTTPS dentro del contenedor.
        if (app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        app.UseCors("AllowFrontend");
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }
}
