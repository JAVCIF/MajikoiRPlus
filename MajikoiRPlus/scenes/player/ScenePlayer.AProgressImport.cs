using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MajikoiRPlus.Player;

// Fork: avance de S y la serie A importado del Config.dat del juego original (CG vistas, escenas del Event mode y música escuchada).
// visual.dat y event.dat van creciendo de A-1 a A-5 y el de cada juego suelto es el comienzo exacto del de la
// Special Edition, así que sus índices valen entre ediciones. bgm.dat no: la música solo se toma si el bloque
// tiene exactamente tantas filas como el bgm.dat del juego cargado.
public partial class ScenePlayer
{
    private const int AConfigVersion = 0x6e;
    private const int AConfigBgmBlock = 2, AConfigVisualBlock = 3, AConfigEventBlock = 8;

    // Bloques del Config.dat de S / serie A: versión 0x6e, título SJIS y bloques zlib (tamaño, tamaño comprimido).
    // Un bloque de tamaño 0 no lleva tamaño comprimido.
    private static List<byte[]>? ReadAConfig(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        byte[] data = File.ReadAllBytes(path);
        if (data.Length < 8 || BitConverter.ToInt32(data, 0) != AConfigVersion)
        {
            return null;
        }

        int p = Array.IndexOf(data, (byte)0, 4);
        if (p < 0)
        {
            return null;
        }

        p++;
        var blocks = new List<byte[]>();
        while (p + 4 <= data.Length)
        {
            int raw = BitConverter.ToInt32(data, p);
            if (raw == 0)
            {
                blocks.Add(Array.Empty<byte>());
                p += 4;
                continue;
            }

            if (p + 8 > data.Length)
            {
                return null;
            }

            int packed = BitConverter.ToInt32(data, p + 4);
            p += 8;
            if (raw < 0 || packed < 0 || p + packed > data.Length)
            {
                return null;
            }

            byte[] block = Inflate(data, p, packed);
            if (block.Length != raw)
            {
                return null;
            }

            blocks.Add(block);
            p += packed;
        }

        return blocks;
    }

    private List<byte[]>? _aConfigBlocks;
    private bool _aConfigRead;

    private List<byte[]>? AConfigBlocks()
    {
        if (!_aConfigRead)
        {
            _aConfigRead = true;
            try
            {
                _aConfigBlocks = OriginalSaveFolder() is string folder
                    ? ReadAConfig(Nexas.Pac.GamePath.Resolve(folder, "Config.dat"))
                    : null;
            }
            catch (Exception)
            {
                _aConfigBlocks = null;
            }
        }

        return _aConfigBlocks;
    }

    private static bool AConfigFlag(List<byte[]> blocks, int block, int index) =>
        block < blocks.Count && index >= 0 && index * 4 + 4 <= blocks[block].Length && BitConverter.ToInt32(blocks[block], index * 4) != 0;

    private void ImportAProgress()
    {
        if (_originalGame || _game == null || AConfigBlocks() is not List<byte[]> blocks)
        {
            return;
        }

        int images = 0, scenes = 0, music = 0;
        if (blocks.Count > AConfigVisualBlock)
        {
            for (int i = 0; i < blocks[AConfigVisualBlock].Length / 4; i++)
            {
                if (!AConfigFlag(blocks, AConfigVisualBlock, i) || _game.VisualRow(i) is not object[] row)
                {
                    continue;
                }

                foreach (object value in new[] { row[8], row[9] })
                {
                    if (value is string name && name.Length > 0 && _system.SeenImages.Add(name.ToLowerInvariant()))
                    {
                        images++;
                    }
                }
            }
        }

        if (blocks.Count > AConfigEventBlock && _game.Events is { } events)
        {
            for (int i = 0; i < events.Rows.Count; i++)
            {
                if (AConfigFlag(blocks, AConfigEventBlock, i) && events.Rows[i].Length > 4 &&
                    events.Rows[i][4] is string { Length: > 0 } script && _system.PlayedScripts.Add(script.ToLowerInvariant()))
                {
                    scenes++;
                }
            }
        }

        if (blocks.Count > AConfigBgmBlock && _game.Bgm is { } bgm && blocks[AConfigBgmBlock].Length / 4 == bgm.Rows.Count)
        {
            for (int i = 0; i < bgm.Rows.Count; i++)
            {
                if (AConfigFlag(blocks, AConfigBgmBlock, i) && _system.HeardBgm.Add(i))
                {
                    music++;
                }
            }
        }

        if (images + scenes + music > 0)
        {
            MarkSystemDirty();
        }

        Trace($"## avance importado del Config.dat: {images} imágenes, {scenes} escenas, {music} pistas");
    }
}
