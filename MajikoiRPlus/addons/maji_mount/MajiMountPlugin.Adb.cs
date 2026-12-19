#if TOOLS
using System.IO;
using Godot;

namespace MajikoiRPlus.Editor;

// Fork (Majikoi R+): el editor arranca adb.exe por el perfil de exportación de Android y adb se
// queda vivo después de cerrar Godot, con la carpeta del proyecto como directorio de trabajo,
// así que la bloquea (no se puede borrar ni mover). Al abrir el editor se activa
// "Shutdown ADB on Exit" y, al cerrarlo, se apaga adb por si acaso.
public partial class MajiMountPlugin
{
    private const string AdbShutdownSetting = "export/android/shutdown_adb_on_exit";
    private const string AndroidSdkSetting = "export/android/android_sdk_path";

    private static void ConfigureAdbShutdown()
    {
        EditorSettings settings = EditorInterface.Singleton.GetEditorSettings();
        if (settings.HasSetting(AdbShutdownSetting) && !settings.GetSetting(AdbShutdownSetting).AsBool())
        {
            settings.SetSetting(AdbShutdownSetting, true);
            GD.Print("[Majikoi R+] Shutdown ADB on Exit activado en la configuración del editor.");
        }
    }

    private static void StopAdb()
    {
        EditorSettings settings = EditorInterface.Singleton.GetEditorSettings();
        if (!settings.HasSetting(AndroidSdkSetting))
        {
            return;
        }

        string sdk = settings.GetSetting(AndroidSdkSetting).AsString();
        if (string.IsNullOrEmpty(sdk))
        {
            return;
        }

        string adb = Path.Combine(sdk, "platform-tools", OS.GetName() == "Windows" ? "adb.exe" : "adb");
        if (File.Exists(adb))
        {
            OS.Execute(adb, new[] { "kill-server" });
        }
    }
}
#endif
