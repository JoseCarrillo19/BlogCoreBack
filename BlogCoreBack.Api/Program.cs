using BlogCoreBack.Api.Extensions;
using BlogCoreBack.Infrastructure.Persistence;
using BlogCoreBack.Infrastructure.Seed;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

// Compatibilidad DateTime con Npgsql (equivalente a datetime2 de SQL Server).
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Render (y otros PaaS) inyectan PORT; el contenedor debe escuchar ahí.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddBlogCoreApi(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

if (args.Contains("--seed-demo-curso"))
{
    await DemoCursoSeeder.SeedAsync(app.Services);
    return;
}

app.UseBlogCorePipeline();

app.Run();
