# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy solution and project files
COPY OhMySlave.slnx .
COPY src/OhMySlave.Core/OhMySlave.Core.csproj src/OhMySlave.Core/
COPY src/OhMySlave.Db/OhMySlave.Db.csproj src/OhMySlave.Db/
COPY src/OhMySlave.Api/OhMySlave.Api.csproj src/OhMySlave.Api/
COPY src/OhMySlave.Web/OhMySlave.Web.csproj src/OhMySlave.Web/

# Restore dependencies
RUN dotnet restore src/OhMySlave.Api/OhMySlave.Api.csproj
RUN dotnet restore src/OhMySlave.Web/OhMySlave.Web.csproj

# Copy source code
COPY src/ src/

# Build API
RUN dotnet publish src/OhMySlave.Api/OhMySlave.Api.csproj -c Release -o /app/api --no-restore

# Build Web
RUN dotnet publish src/OhMySlave.Web/OhMySlave.Web.csproj -c Release -o /app/web --no-restore

# Runtime stage for API
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS api-runtime
WORKDIR /app
COPY --from=build /app/api .

# Create data directory
RUN mkdir -p /app/data

EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "OhMySlave.Api.dll"]

# Runtime stage for Web
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS web-runtime
WORKDIR /app
COPY --from=build /app/web .

EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "OhMySlave.Web.dll"]
