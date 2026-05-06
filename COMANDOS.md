# =========================
# 0. PREPARACIÓN
# =========================
dotnet --version

dotnet new sln -n WebApi
dotnet new gitignore

# Certificado HTTPS (evita warnings)
dotnet dev-certs https --trust

# =========================
# 1. CREAR PROYECTOS
# =========================

dotnet new webapi -n "WebApi.API" -o "WebApi.API" -f net8.0 --use-controllers

dotnet new classlib -n "WebApi.Application" -o "WebApi.Application" -f net8.0
dotnet new classlib -n "WebApi.Domain" -o "WebApi.Domain" -f net8.0
dotnet new classlib -n "WebApi.Infrastructure" -o "WebApi.Infrastructure" -f net8.0

# =========================
# 2. AGREGAR A SOLUCIÓN
# =========================

dotnet sln add "WebApi.API/WebApi.API.csproj"
dotnet sln add "WebApi.Application/WebApi.Application.csproj"
dotnet sln add "WebApi.Domain/WebApi.Domain.csproj"
dotnet sln add "WebApi.Infrastructure/WebApi.Infrastructure.csproj"

# =========================
# 3. REFERENCIAS
# =========================

# API -> Application + Infrastructure
dotnet add "WebApi.API/WebApi.API.csproj" reference "WebApi.Application/WebApi.Application.csproj"
dotnet add "WebApi.API/WebApi.API.csproj" reference "WebApi.Infrastructure/WebApi.Infrastructure.csproj"

# Application -> Domain
dotnet add "WebApi.Application/WebApi.Application.csproj" reference "WebApi.Domain/WebApi.Domain.csproj"

# Infrastructure -> Domain + Infrastructure
dotnet add "WebApi.Infrastructure/WebApi.Infrastructure.csproj" reference "WebApi.Domain/WebApi.Domain.csproj"

dotnet add "WebApi.Infrastructure/WebApi.Infrastructure.csproj" reference "WebApi.Application/WebApi.Application.csproj"

# =========================
# 4. PAQUETES
# =========================

# Swagger
dotnet add WebApi.API package Swashbuckle.AspNetCore
dotnet add WebApi.API package Serilog.AspNetCore
dotnet add WebApi.API package Serilog.Sinks.Console
dotnet add WebApi.API package Serilog.Sinks.File
dotnet add WebApi.API package Serilog.Settings.Configuration

# AutoMapper
dotnet add WebApi.Application package AutoMapper

# Http
dotnet add WebApi.Infrastructure package Microsoft.Extensions.Http

# =========================
# 5. ESTRUCTURA DE CARPETAS
# =========================

New-Item -ItemType Directory -Force -Path "WebApi.API/Controllers"
New-Item -ItemType Directory -Force -Path "WebApi.API/Extensions"
New-Item -ItemType Directory -Force -Path "WebApi.API/Middleware"

New-Item -ItemType Directory -Force -Path "WebApi.Domain/Entities"
New-Item -ItemType Directory -Force -Path "WebApi.Domain/Interfaces"

New-Item -ItemType Directory -Force -Path "WebApi.Application/DTOs"
New-Item -ItemType Directory -Force -Path "WebApi.Application/Interfaces"
New-Item -ItemType Directory -Force -Path "WebApi.Application/Interfaces/Repositories"
New-Item -ItemType Directory -Force -Path "WebApi.Application/Interfaces/Services"
New-Item -ItemType Directory -Force -Path "WebApi.Application/Services"
New-Item -ItemType Directory -Force -Path "WebApi.Application/Mapper"
New-Item -ItemType Directory -Force -Path "WebApi.Application/UseCases"
New-Item -ItemType Directory -Force -Path "WebApi.Application/UseCases/User"

New-Item -ItemType Directory -Force -Path "WebApi.Infrastructure/Data"
New-Item -ItemType Directory -Force -Path "WebApi.Infrastructure/Repositories"

# =========================
# 6. LIMPIAR ARCHIVOS DEFAULT
# =========================

Remove-Item "WebApi.Domain/Class1.cs" -ErrorAction SilentlyContinue
Remove-Item "WebApi.Application/Class1.cs" -ErrorAction SilentlyContinue
Remove-Item "WebApi.Infrastructure/Class1.cs" -ErrorAction SilentlyContinue

# =========================
# 7. BUILD
# =========================

dotnet restore
dotnet build

# =========================
# 8. RUN
# =========================

dotnet run --project WebApi.API