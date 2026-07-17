# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BlogCoreBack.sln ./
COPY BlogCoreBack.Api/BlogCoreBack.Api.csproj BlogCoreBack.Api/
COPY BlogCoreBack.Application/BlogCoreBack.Application.csproj BlogCoreBack.Application/
COPY BlogCoreBack.Domain/BlogCoreBack.Domain.csproj BlogCoreBack.Domain/
COPY BlogCoreBack.Infrastructure/BlogCoreBack.Infrastructure.csproj BlogCoreBack.Infrastructure/
COPY BlogCoreBack.Test/BlogCoreBack.Test.csproj BlogCoreBack.Test/

RUN dotnet restore BlogCoreBack.Api/BlogCoreBack.Api.csproj

COPY . .
RUN dotnet publish BlogCoreBack.Api/BlogCoreBack.Api.csproj -c Release -o /app/publish --no-restore

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BlogCoreBack.Api.dll"]
