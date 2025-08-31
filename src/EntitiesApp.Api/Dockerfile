FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/EntitiesApp.Api/EntitiesApp.Api.csproj", "src/EntitiesApp.Api/"]
COPY ["src/EntitiesApp.Application/EntitiesApp.Application.csproj", "src/EntitiesApp.Application/"]
COPY ["src/EntitiesApp.Domain/EntitiesApp.Domain.csproj", "src/EntitiesApp.Domain/"]
COPY ["src/EntitiesApp.Infrastructure/EntitiesApp.Infrastructure.csproj", "src/EntitiesApp.Infrastructure/"]
RUN dotnet restore "src/EntitiesApp.Api/EntitiesApp.Api.csproj"
COPY . .
WORKDIR "/src/src/EntitiesApp.Api"
RUN dotnet build "EntitiesApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "EntitiesApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EntitiesApp.Api.dll"]
