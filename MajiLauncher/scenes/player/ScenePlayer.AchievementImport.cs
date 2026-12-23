using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using MajiRemake.Achievements;
using Nexas.Formats;

namespace MajiRemake.Player;

// Retroactive achievements for S and the A series from the original game's Script.dat
// (Documents\みなとそふと\<game>\Save). Each script stores one byte per checkpoint (op 29) telling whether that
// line was read. An ending's voice line that was read = that ending was seen.
//
// The flags are indexed by checkpoint number, and that number differs between editions (the standalone A-3 has
// ~1% fewer than the Special Edition in almost every script). So a script is only used when its checkpoint count
// matches the loaded game EXACTLY; otherwise it is skipped and nothing is unlocked by mistake.
//
// Open question: a fallback for other editions using the CGs seen in Config.dat (stored per image, not per line),
// with each route's final CG. Not done: it needs an ending -> CG list and knowing how each edition stores that block.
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

            // Endings by script (S, A-1): counted when its last line was read.
            if (endings != null && endings.TryGetValue(name, out string? scriptEnding) && lines.Count > 0 &&
                entry.Executed[lines[^1].Checkpoint] != 0 && AchievementService.Instance.Unlock(scriptEnding, false, this))
            {
                unlocked++;
            }
        }

        int fromScenes = ImportEndingsFromScenes(game, exactScripts);
        Trace($"## retroactive achievements {game}: {used} scripts used, {skipped} from another edition (skipped), {unlocked} unlocked, {fromScenes} from seen scenes");
    }

    // Script lines: checkpoint (op 29) where each text starts and its voice (if any).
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

            // A string literal is op 0 (string index) followed by op 5 with a non-zero argument.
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
