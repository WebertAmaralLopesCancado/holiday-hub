# syntax=docker/dockerfile:1
# Build context: repository root (docker compose build / docker build -f src/HolidayHub.Worker/Dockerfile .)

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/HolidayHub.Domain/HolidayHub.Domain.csproj src/HolidayHub.Domain/
COPY src/HolidayHub.Application/HolidayHub.Application.csproj src/HolidayHub.Application/
COPY src/HolidayHub.Infrastructure/HolidayHub.Infrastructure.csproj src/HolidayHub.Infrastructure/
COPY src/HolidayHub.Worker/HolidayHub.Worker.csproj src/HolidayHub.Worker/
RUN dotnet restore src/HolidayHub.Worker/HolidayHub.Worker.csproj

COPY src/HolidayHub.Domain/ src/HolidayHub.Domain/
COPY src/HolidayHub.Application/ src/HolidayHub.Application/
COPY src/HolidayHub.Infrastructure/ src/HolidayHub.Infrastructure/
COPY src/HolidayHub.Worker/ src/HolidayHub.Worker/
RUN dotnet publish src/HolidayHub.Worker/HolidayHub.Worker.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "HolidayHub.Worker.dll"]
