
# syntax=docker/dockerfile:1

# Byg API med .NET 8
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Kopier projektfilerne først
COPY ["McQueenMotors.API/McQueenMotors.API.csproj", "McQueenMotors.API/"]
COPY ["McQueenMotors.Application/McQueenMotors.Application.csproj", "McQueenMotors.Application/"]
COPY ["McQueenMotors.Domain/McQueenMotors.Domain.csproj", "McQueenMotors.Domain/"]
COPY ["McQueenMotors.Infrastructure/McQueenMotors.Infrastructure.csproj", "McQueenMotors.Infrastructure/"]

# Hent NuGet-pakker, og gem dem i en vedvarende cache
RUN --mount=type=cache,id=mcqueen-nuget,target=/root/.nuget/packages \
    dotnet restore "McQueenMotors.API/McQueenMotors.API.csproj" \
    --disable-parallel \
    --source https://api.nuget.org/v3/index.json

# Kopier resten af kildekoden
COPY . .

# Publicer uden at hente pakker igen
WORKDIR /src/McQueenMotors.API

RUN --mount=type=cache,id=mcqueen-nuget,target=/root/.nuget/packages \
    dotnet publish "McQueenMotors.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Kør API'et
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "McQueenMotors.API.dll"]
