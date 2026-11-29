@echo off
cd /d "%~dp0"
chcp 65001 >nul
dotnet run -- --demo
pause
