@echo off
echo Starting OhMySlave API...
cd /d %~dp0
dotnet run --project src/OhMySlave.Api/OhMySlave.Api.csproj --urls "http://localhost:5257"
