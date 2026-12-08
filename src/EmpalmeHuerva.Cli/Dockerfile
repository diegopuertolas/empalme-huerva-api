# Fase 1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["EmpalmeHuerva.Cli.csproj", "./"]
RUN dotnet restore "EmpalmeHuerva.Cli.csproj"

COPY . .
RUN dotnet publish "EmpalmeHuerva.Cli.csproj" -c Release -o /app/publish --no-restore

# Fase 2
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EmpalmeHuerva.Cli.dll"]