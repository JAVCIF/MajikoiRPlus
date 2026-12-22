using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MajiRemake.Player;

// Progress for S and the A series imported from the original game's Config.dat (seen CGs, Event mode scenes and heard music).
// visual.dat and event.dat grow from A-1 to A-5 and each standalone game's table is exactly the start of the
// Special Edition's, so their indexes are valid across editions. bgm.dat is not: music is only taken when the block
// has exactly as many rows as the loaded game's bgm.dat.
public partial class ScenePlayer
{
    private const int AConfigVersion = 0x6e;
    private const int AConfigBgmBlock = 2, AConfigVisualBlock = 3, AConfigEventBlock = 8;

    // Blocks of the S / A-series Config.dat: version 0x6e, SJIS title, then zlib blocks (size, packed size).
    // A block of size 0 has no packed size.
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

        Trace($"## progress imported from Config.dat: {images} images, {scenes} scenes, {music} tracks");
    }
}
