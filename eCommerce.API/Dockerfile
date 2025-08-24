# Base image (runtime only)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 9090
EXPOSE 9091

# Build image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files
COPY ["eCommerce.API/eCommerce.API.csproj", "eCommerce.API/"]
COPY ["eCommerce.Core/eCommerce.Core.csproj", "eCommerce.Core/"]
COPY ["eCommerce.Infrastructure/eCommerce.Infrastructure.csproj", "eCommerce.Infrastructure/"]
COPY ["eCommerce.API/eCommerce.API.sln", "eCommerce.API/"]

# Restore dependencies at solution level
RUN dotnet restore "eCommerce.API/eCommerce.API.sln"

# Copy everything else
COPY . .

# Build solution
WORKDIR "/src/eCommerce.API"
RUN dotnet build "eCommerce.API.sln" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR "/src/eCommerce.API"
RUN dotnet publish "eCommerce.API.sln" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV POSTGRES_PASSWORD=admin
ENV POSTGRES_HOST=localhost
ENTRYPOINT ["dotnet", "eCommerce.API.dll"]
