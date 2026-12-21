# Majikoi R+

Fork independiente de [MajiLauncher](https://github.com/adarec1994/MajiLauncher) (BSD-3, © 2026 Matthew), mantenido por JAVCIF.
Remake en Godot del motor NeXAS de Majikoi! para Windows, Linux y Android: lee los archivos originales directamente desde tus instalaciones.

## Aviso

Los juegos NO están incluidos: necesitas tu propia copia legítima. Este repositorio tampoco incluye parches de traducción ni recursos de los juegos; los paquetes de idioma se colocan aparte en `MajikoiRPlus/lang/`.

## Características (heredadas del proyecto original)

- Sin cambiar la configuración regional del sistema.
- Rebuilt config menus
![NewConfigMenu.png](Images/NewConfigMenu.png)
- Texture Upscaling
- Support for higher resolutions
![Resolution.png](Images/Resolution.png)
- Linux support
- Android support --- no IOS due to apple store
![Android_1.png](Images/Android_1.png)
![Android_2.png](Images/Android_2.png)
- Supports Majikoi, Majikoi S, Majikoi A1-5, Majikoi A-Plus, Drama CD's 1-5.
- Controller support.
- Achievements for every game and the minigames.
![Achievements.png](Images/Achievements.png)
- Mahjong and Kawakami Taisen require Majikoi! R for PS3. Use **Browse** to select a decrypted ISO or a folder containing the PS3 game files. The launcher reads the artwork directly without extracting it.
![Minigames.png](Images/Minigames.png)

## Getting started

1. Open Majikoi R+ and click the settings gear.
![Installation_1.png](Images/Installation_1.png)
2. Click **Browse**
![Installation_2.png](Images/Installation_2.png)
2. Browse to the folder with your game installations
![Installation_3.png](Images/Installation_3.png)
3. The launcher scans all subfolders and saves the games it finds. Close Settings, select a game and click **Play**.

En Android, copia al teléfono la carpeta de cada juego (la que tiene los `.pac`) y elígela con **Browse…**; la primera vez Android pide "Acceso a todos los archivos" para la app.

## Compilar y probar

El proyecto se abre y se exporta con **Godot 4.7.1 .NET** (la versión "mono"). Visual Studio / VS Code compilan el C#, pero el `.exe` y el `.apk` los arma el exportador de Godot.

### Preparación (una sola vez)

1. Instala el [.NET SDK](https://dotnet.microsoft.com/download) y descomprime Godot 4.7.1 .NET (por defecto los scripts lo buscan en `C:\Godot\Godot_v4.7.1-stable_mono_win64`).
2. Abre el proyecto en Godot y ve a **Editor → Manage Export Templates → Download and Install**. Marca **Windows** y/o **Android**.
3. Solo para Android: instala Android Studio (o el Android SDK y un JDK 17) y en **Editor → Editor Settings → Export → Android** pon:
   - **Android SDK Path**: normalmente `C:\Users\<usuario>\AppData\Local\Android\Sdk`
   - **Java SDK Path**: por ejemplo el que trae Android Studio, `C:\Program Files\Android\Android Studio\jbr`

### Exportar

Desde VS Code: **Terminal → Run Task…** y elige:

- **APK de Android (y se instala si hay teléfono por USB)** → `build/android/MajikoiRPlus-Android.apk` (debug). Si hay un teléfono conectado con la depuración USB activada, lo instala con `adb`.
- **Exe de Windows** → `build/windows/MajikoiRPlus.exe` (release). Para compartirlo pasa la carpeta completa: el exe va con su `.pck` y la carpeta `data_MajikoiRPlus_*`.

Sin VS Code, corre `MajikoiRPlus\build_android.bat` o `MajikoiRPlus\build_windows.bat`. Si Godot está en otra ruta, pásala como argumento (la carpeta o el `.exe`) o ponla en la variable de entorno `GODOT`. En Linux: `MajikoiRPlus/build_launcher_linux.sh /ruta/a/Godot_v4.7.1-stable_mono_linux.x86_64`.

Los paquetes de idioma que tengas en `MajikoiRPlus/lang/` se meten en el exe/APK al exportar.

### Depurar en PC

En VS Code (pestaña **Run and Debug**) están **Majikoi R+**, **Majikoi R+ (con --trace)** y **Abrir el editor de Godot**; usan la variable de entorno `GODOT` con la ruta del `.exe` de Godot.

### Registros (trace)

Activa **Save logs (trace)** en el engranaje del launcher (o arranca con `--trace`). Cada juego escribe su `trace_<juego>.txt`; adjúntalo al reportar un problema. Si pasa de 400 MB sigue en `trace_<juego>_2.txt`, etc.

- **PC**: botón **Open logs folder** en el mismo panel (en Windows, `%APPDATA%\Godot\app_userdata\Majikoi R+\debug_run`).
- **Android**: conecta el teléfono al PC y abre `Almacenamiento interno compartido\Android\data\com.javcif.majikoirplus\files\debug\<juego>\`. Si un archivo recién escrito no aparece, desconecta y vuelve a conectar el cable.

## Credits
[Daybreak Translations](https://daybreaktl.wordpress.com/)

[Majitranslations](https://majitranslations.wordpress.com/)
