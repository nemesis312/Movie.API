FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Movie.API/Movie.API.csproj", "Movie.API/"]
COPY ["Movie.API.ServiceDefaults/Movie.API.ServiceDefaults.csproj", "Movie.API.ServiceDefaults/"]
RUN dotnet restore "Movie.API/Movie.API.csproj"

COPY Movie.API/ Movie.API/
COPY Movie.API.ServiceDefaults/ Movie.API.ServiceDefaults/
RUN dotnet build "Movie.API/Movie.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Movie.API/Movie.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Movie.API.dll"]
