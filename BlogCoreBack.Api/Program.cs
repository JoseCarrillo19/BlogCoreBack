using BlogCoreBack.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBlogCoreApi(builder.Configuration);

var app = builder.Build();

app.UseBlogCorePipeline();

app.Run();
