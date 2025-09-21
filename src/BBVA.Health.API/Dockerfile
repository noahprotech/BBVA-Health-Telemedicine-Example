FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/BBVA.Health.API/BBVA.Health.API.csproj", "src/BBVA.Health.API/"]
COPY ["src/BBVA.Health.Core/BBVA.Health.Core.csproj", "src/BBVA.Health.Core/"]
COPY ["src/BBVA.Health.Infrastructure/BBVA.Health.Infrastructure.csproj", "src/BBVA.Health.Infrastructure/"]
RUN dotnet restore "src/BBVA.Health.API/BBVA.Health.API.csproj"
COPY . .
WORKDIR "/src/src/BBVA.Health.API"
RUN dotnet build "BBVA.Health.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "BBVA.Health.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BBVA.Health.API.dll"]
