@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo Install .NET 8 SDK from https://dotnet.microsoft.com/download/dotnet/8.0 & pause & exit /b 1)
dotnet build
if errorlevel 1 (pause & exit /b 1)
start "AutoService API" cmd /k dotnet run --no-build --urls http://127.0.0.1:5080
powershell -NoProfile -Command "$u='http://127.0.0.1:5080'; for($i=0;$i -lt 40;$i++){try{$null=Invoke-WebRequest -UseBasicParsing ($u+'/api/requests') -TimeoutSec 2; Start-Process $u; exit 0}catch{Start-Sleep 1}}; Write-Host 'Server did not respond. Check API window.'; exit 1"
if errorlevel 1 pause
