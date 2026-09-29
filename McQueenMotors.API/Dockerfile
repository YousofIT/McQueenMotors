# -------------------------
# Build stage
# -------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["McQueenMotors.API/McQueenMotors.API.csproj", "McQueenMotors.API/"]
COPY ["McQueenMotors.Application/McQueenMotors.Application.csproj", "McQueenMotors.Application/"]
COPY ["McQueenMotors.Domain/McQueenMotors.Domain.csproj", "McQueenMotors.Domain/"]
COPY ["McQueenMotors.Infrastructure/McQueenMotors.Infrastructure.csproj", "McQueenMotors.Infrastructure/"]

# Restore NuGet packages
RUN dotnet restore "McQueenMotors.API/McQueenMotors.API.csproj"

# Copy the rest of the source code
COPY . .

# Publish API
WORKDIR "/src/McQueenMotors.API"
RUN dotnet publish "McQueenMotors.API.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false


# -------------------------
# Runtime stage
# -------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "McQueenMotors.API.dll"]