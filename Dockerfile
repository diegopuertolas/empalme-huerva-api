# Fase 1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/EmpalmeHuerva.Domain/EmpalmeHuerva.Domain.csproj", "src/EmpalmeHuerva.Domain/"]
COPY ["src/EmpalmeHuerva.Repositories/EmpalmeHuerva.Repositories.csproj", "src/EmpalmeHuerva.Repositories/"]
COPY ["src/EmpalmeHuerva.Services/EmpalmeHuerva.Services.csproj", "src/EmpalmeHuerva.Services/"]
COPY ["src/EmpalmeHuerva.Api/EmpalmeHuerva.Api.csproj", "src/EmpalmeHuerva.Api/"]

RUN dotnet restore "src/EmpalmeHuerva.Api/EmpalmeHuerva.Api.csproj"

COPY src/ src/
RUN dotnet publish "src/EmpalmeHuerva.Api/EmpalmeHuerva.Api.csproj" -c Release -o /app/publish --no-restore

# Fase 2
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "EmpalmeHuerva.Api.dll"]