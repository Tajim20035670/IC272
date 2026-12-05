@echo off
title ICT272Web - ASP.NET Core MVC
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo.
    echo   .NET SDK was not found on this PC.
    echo   Install it first:  https://dot.net/download
    echo   ^(.NET 10 SDK, or .NET 8 SDK^)
    echo.
    pause
    exit /b 1
)

echo Starting ICT272Web...
echo Your browser should open automatically.
echo Press Ctrl+C in this window to stop the website.
echo.
dotnet run --project "ICT272Web\ICT272Web.csproj"

echo.
echo The website has stopped.
pause
