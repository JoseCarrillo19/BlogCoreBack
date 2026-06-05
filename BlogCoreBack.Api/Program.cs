using BlogCoreBack.Api.Extensions;
using BlogCoreBack.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBlogCoreApi(builder.Configuration);

var app = builder.Build();

if (args.Contains("--seed-demo-curso"))
{
    await DemoCursoSeeder.SeedAsync(app.Services);
    return;
}

app.UseBlogCorePipeline();

app.Run();
