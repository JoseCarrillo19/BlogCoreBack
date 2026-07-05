FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BlogCoreBack.Api/BlogCoreBack.Api.csproj BlogCoreBack.Api/
COPY BlogCoreBack.Application/BlogCoreBack.Application.csproj BlogCoreBack.Application/
COPY BlogCoreBack.Infrastructure/BlogCoreBack.Infrastructure.csproj BlogCoreBack.Infrastructure/
COPY BlogCoreBack.Domain/BlogCoreBack.Domain.csproj BlogCoreBack.Domain/

RUN dotnet restore BlogCoreBack.Api/BlogCoreBack.Api.csproj

COPY . .
WORKDIR /src/BlogCoreBack.Api
RUN dotnet publish BlogCoreBack.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .
EXPOSE 8080

ENTRYPOINT ["dotnet", "BlogCoreBack.Api.dll"]
