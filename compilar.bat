@echo off
setlocal
cd /d "%~dp0"
title Compilando CGNTV Error Creator

rem Uso:
rem   compilar.bat          -> version autonoma (no necesita .NET en la otra PC)
rem   compilar.bat ligero   -> exe pequeno (la otra PC necesita .NET Desktop Runtime)

set "SALIDA=%~dp0publicar"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo No se encontro el SDK de .NET. Instalalo desde https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

if exist "%SALIDA%" rmdir /s /q "%SALIDA%"

if /i "%~1"=="ligero" (
    echo Compilando version ligera ^(requiere .NET Desktop Runtime^)...
    dotnet publish CGNTVErrorCreator.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=none -p:DebugSymbols=false -o "%SALIDA%"
) else (
    echo Compilando version autonoma...
    dotnet publish CGNTVErrorCreator.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -p:DebugSymbols=false -o "%SALIDA%"
)

if errorlevel 1 (
    echo.
    echo ERROR: la compilacion fallo. Revisa los mensajes de arriba.
    pause
    exit /b 1
)

echo.
echo Listo. El programa esta en:
echo   %SALIDA%\CGNTVErrorCreator.exe
pause
endlocal
