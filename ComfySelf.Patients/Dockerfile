
# ==========================================
# 1. BASE - ASP.NET Core Runtime
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base

WORKDIR /app

EXPOSE 8080


# ==========================================
# 2. BUILD - .NET SDK
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Shared configuration
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]

# API
COPY ["ComfySelf.Patients/ComfySelf.Patients.API.csproj", "ComfySelf.Patients/"]

# Application
COPY ["ComfySelf.Patients.Application/ComfySelf.Patients.Application.csproj", "ComfySelf.Patients.Application/"]

# Domain
COPY ["ComfySelf.Patients.Domain/ComfySelf.Patients.Domain.csproj", "ComfySelf.Patients.Domain/"]

# Infrastructure
COPY ["ComfySelf.Patients.Infrastructure/ComfySelf.Patients.Infrastructure.csproj", "ComfySelf.Patients.Infrastructure/"]

# Restore NuGet packages
RUN dotnet restore "ComfySelf.Patients/ComfySelf.Patients.API.csproj"

# Copy remaining source code
COPY . .

# Build application
WORKDIR /src/ComfySelf.Patients

RUN dotnet build "ComfySelf.Patients.API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/build


# ==========================================
# 3. PUBLISH
# ==========================================
FROM build AS publish

ARG BUILD_CONFIGURATION=Release

RUN dotnet publish "ComfySelf.Patients.API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false


# ==========================================
# 4. FINAL - Production Runtime
# ==========================================
FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ComfySelf.Patients.API.dll"]
