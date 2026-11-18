
# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore
COPY McQueenMotors.Client/McQueenMotors.Client.csproj McQueenMotors.Client/

RUN dotnet restore McQueenMotors.Client/McQueenMotors.Client.csproj \
    --source https://api.nuget.org/v3/index.json \
    --disable-parallel

# Publish
COPY McQueenMotors.Client/ McQueenMotors.Client/

RUN dotnet publish McQueenMotors.Client/McQueenMotors.Client.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Docker config
RUN cp /app/publish/wwwroot/appsettings.Docker.json /app/publish/wwwroot/appsettings.json

# Webserver
FROM nginx:alpine
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY McQueenMotors.Client/nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
