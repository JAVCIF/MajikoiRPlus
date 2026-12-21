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
set "OUT=%PROJECT%\..\build\android"
if not exist "%OUT%" mkdir "%OUT%"

echo Exportando el APK de Android (debug)...
"%GODOT_EXE%" --headless --path "%PROJECT%" --export-debug "Android" "%OUT%\MajikoiRPlus-Android.apk"
if errorlevel 1 goto failed
if not exist "%OUT%\MajikoiRPlus-Android.apk" goto failed
echo Listo: %OUT%\MajikoiRPlus-Android.apk

rem Si adb esta disponible y hay un telefono conectado por USB, lo instala (-d: el de USB, aunque haya un emulador).
where adb >nul 2>nul
if not errorlevel 1 goto haveadb
if not exist "%LOCALAPPDATA%\Android\Sdk\platform-tools\adb.exe" goto end
set "PATH=%LOCALAPPDATA%\Android\Sdk\platform-tools;%PATH%"
:haveadb
where adb >nul 2>nul
if errorlevel 1 goto end
adb -d get-state >nul 2>nul
if errorlevel 1 (
    echo No hay telefono conectado: instala el APK a mano o conecta el telefono y vuelve a correr esto.
    goto end
)
echo Instalando en el telefono conectado...
adb -d install -r "%OUT%\MajikoiRPlus-Android.apk"
goto end

:failed
echo La exportacion fallo. Revisa en Godot: plantillas de exportacion instaladas (Editor ^> Manage Export Templates)
echo y las rutas de Android SDK y Java SDK (Editor ^> Editor Settings ^> Export ^> Android).
exit /b 1

:end
endlocal
