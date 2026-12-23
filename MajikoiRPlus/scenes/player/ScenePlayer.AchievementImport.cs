using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using MajikoiRPlus.Achievements;
using Nexas.Formats;

namespace MajikoiRPlus.Player;

// Fork: logros retroactivos para S y la serie A a partir del Script.dat del juego original
// (Documentos\みなとそふと\<juego>\Save). Cada script guarda un byte por punto de control (op 29) que dice
// si esa línea se leyó. Una línea con la voz de un final leída = ese final ya se vio.
//
// Las marcas van por número de punto de control, y ese número cambia entre ediciones (la A-3 suelta tiene
// ~1 % menos que la SE en casi todos los scripts). Por eso solo se usa un script si su número de puntos de
// control coincide EXACTO con el del juego cargado; si no, se salta y no se desbloquea nada por error.
//
// Pendiente de decidir: un respaldo para ediciones distintas usando las CG vistas del Config.dat (van por
// imagen, no por línea), con la CG final de cada ruta. No está hecho: hace falta la lista final→CG y saber
// cómo guarda cada edición ese bloque.
public partial class ScenePlayer
{
    private static readonly Regex ImportVoiceTag = new(@"@v([0-9A-Za-z_]+)", RegexOptions.Compiled);

    private void ImportAchievementProgress()
    {
        if (AchievementGame is not string game || _game == null || OriginalSaveFolder() is not string folder)
        {
            return;
        }

        GameEndings.TryGetValue(game, out Dictionary<string, string>? endings);
        GameVoices.TryGetValue(game, out Dictionary<string, string>? voices);
        if (endings == null && voices == null)
        {
            return;
        }

        List<OgScriptEntry>? entries;
        try
        {
            entries = ReadOgScripts(Nexas.Pac.GamePath.Resolve(folder, "Script.dat"));
        }
        catch (Exception)
        {
            entries = null;
        }

        entries ??= new List<OgScriptEntry>();
        int used = 0, skipped = 0, unlocked = 0;
        var exactScripts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (OgScriptEntry entry in entries)
        {
            if (entry.Executed.Length == 0 || _game.LoadScript(entry.Name) is not NexasScript script)
            {
                continue;
            }

            string name = Path.GetFileNameWithoutExtension(entry.Name);
            var lines = ReadCheckpointLines(script, out int checkpoints);
            if (checkpoints != entry.Executed.Length)
            {
                skipped++;
                continue;
            }

            used++;
            exactScripts.Add(entry.Name);
            int lastLine = -1;
            foreach (var (checkpoint, voice) in lines)
            {
                if (entry.Executed[checkpoint] == 0)
                {
                    continue;
                }

                lastLine = Math.Max(lastLine, checkpoint);
                if (voice.Length == 0)
                {
                    continue;
                }

                if (SparkExitSkit(voice, false))
                {
                    unlocked++;
                }

                string? id = null;
                if (voices != null && voices.TryGetValue(voice, out string? v))
                {
                    id = v;
                }
                else if (endings != null && (endings.TryGetValue("*:" + voice, out string? e) || endings.TryGetValue(name + ":" + voice, out e)))
                {
                    id = e;
                }

                if (id != null && AchievementService.Instance.Unlock(id, false, this))
                {
                    unlocked++;
                }
            }

            // Finales por script (S, A-1): se cuenta si se leyó su última línea.
            if (endings != null && endings.TryGetValue(name, out string? scriptEnding) && lines.Count > 0 &&
                entry.Executed[lines[^1].Checkpoint] != 0 && AchievementService.Instance.Unlock(scriptEnding, false, this))
            {
                unlocked++;
            }
        }

        int fromScenes = ImportEndingsFromScenes(game, exactScripts);
        Trace($"## logros retroactivos {game}: {used} scripts usados, {skipped} de otra edición (saltados), {unlocked} desbloqueados, {fromScenes} por escenas vistas");
    }

    // Líneas del script: punto de control (op 29) en que empieza cada texto y la voz que lleva (si la hay).
    private static List<(int Checkpoint, string Voice)> ReadCheckpointLines(NexasScript script, out int checkpoints)
    {
        var lines = new List<(int, string)>();
        int[] code = script.Code;
        int last = -1;
        checkpoints = 0;
        for (int i = 0; i + 1 < code.Length; i += 2)
        {
            int op = code[i], arg = code[i + 1];
            if (op == 29)
            {
                last = arg;
                checkpoints = Math.Max(checkpoints, arg + 1);
                continue;
            }

            // Un texto literal es op 0 (índice de cadena) seguido de op 5 con argumento distinto de 0.
            if (op == 0 && last >= 0 && i + 3 < code.Length && code[i + 2] == 5 && code[i + 3] != 0 &&
                (uint)arg < (uint)script.Strings.Count && script.Strings[arg] is string text && text.Contains('「'))
            {
                Match voice = ImportVoiceTag.Match(text);
                lines.Add((last, voice.Success ? voice.Groups[1].Value : ""));
            }
        }

        return lines;
    }
}
