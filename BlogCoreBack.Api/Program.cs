using BlogCoreBack.Api.Extensions;
using BlogCoreBack.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://+:{port}");

builder.Services.AddBlogCoreApi(builder.Configuration);

var app = builder.Build();

if (args.Contains("--seed-initial-data"))
{
    await InitialDataSeeder.SeedAsync(app.Services);
    return;
}

if (args.Contains("--seed-demo-curso"))
{
    await DemoCursoSeeder.SeedAsync(app.Services);
    return;
}

app.UseBlogCorePipeline();

app.Run();
