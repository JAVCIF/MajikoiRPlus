@echo off
setlocal
rem Ruta del editor de Godot .NET: primer argumento, variable GODOT o la de abajo.
rem Puede ser la carpeta descomprimida o el .exe.
set "GODOT_PATH=%~1"
if "%GODOT_PATH%"=="" set "GODOT_PATH=%GODOT%"
if "%GODOT_PATH%"=="" set "GODOT_PATH=C:\Godot\Godot_v4.7.1-stable_mono_win64"
if exist "%GODOT_PATH%\Godot_v4.7.1-stable_mono_win64_console.exe" (
    set "GODOT_EXE=%GODOT_PATH%\Godot_v4.7.1-stable_mono_win64_console.exe"
) else if exist "%GODOT_PATH%\Godot_v4.7.1-stable_mono_win64.exe" (
    set "GODOT_EXE=%GODOT_PATH%\Godot_v4.7.1-stable_mono_win64.exe"
) else (
    set "GODOT_EXE=%GODOT_PATH%"
)
if not exist "%GODOT_EXE%" (
    echo No se encontro Godot en "%GODOT_PATH%".
    echo Uso: %~nx0 C:\ruta\a\Godot_v4.7.1-stable_mono_win64
    exit /b 1
)

set "PROJECT=%~dp0"
if "%PROJECT:~-1%"=="\" set "PROJECT=%PROJECT:~0,-1%"
set "OUT=%PROJECT%\..\build\windows"
if not exist "%OUT%" mkdir "%OUT%"

echo Exportando el exe de Windows (release)...
"%GODOT_EXE%" --headless --path "%PROJECT%" --export-release "Windows Desktop" "%OUT%\MajikoiRPlus.exe"
if errorlevel 1 goto failed
if not exist "%OUT%\MajikoiRPlus.exe" goto failed
echo Listo: %OUT%\MajikoiRPlus.exe
echo Para compartirlo copia toda la carpeta build\windows (el exe va con su .pck y la carpeta data_MajikoiRPlus).
goto end

:failed
echo La exportacion fallo. Revisa que la plantilla de Windows este instalada (Editor ^> Manage Export Templates).
exit /b 1

:end
endlocal
