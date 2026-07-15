# syntax=docker/dockerfile:1
# Build context: repository root (docker compose build / docker build -f src/HolidayHub.Api/Dockerfile .)

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/HolidayHub.Domain/HolidayHub.Domain.csproj src/HolidayHub.Domain/
COPY src/HolidayHub.Application/HolidayHub.Application.csproj src/HolidayHub.Application/
COPY src/HolidayHub.Infrastructure/HolidayHub.Infrastructure.csproj src/HolidayHub.Infrastructure/
COPY src/HolidayHub.Api/HolidayHub.Api.csproj src/HolidayHub.Api/
RUN dotnet restore src/HolidayHub.Api/HolidayHub.Api.csproj

COPY src/HolidayHub.Domain/ src/HolidayHub.Domain/
COPY src/HolidayHub.Application/ src/HolidayHub.Application/
COPY src/HolidayHub.Infrastructure/ src/HolidayHub.Infrastructure/
COPY src/HolidayHub.Api/ src/HolidayHub.Api/
RUN dotnet publish src/HolidayHub.Api/HolidayHub.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# curl is used by the docker-compose healthcheck to gate the worker's startup
# on migrations being applied (see /health in Program.cs).
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "HolidayHub.Api.dll"]
