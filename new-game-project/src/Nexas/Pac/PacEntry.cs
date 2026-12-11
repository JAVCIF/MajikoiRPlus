namespace Nexas.Pac;

/// <summary>One file stored in a PAC archive.</summary>
public sealed class PacEntry
{
    internal PacEntry(PacArchive archive, int index, string name, uint offset, uint size,
        uint packedSize)
    {
        Archive = archive;
        Index = index;
        Name = name;
        Offset = offset;
        Size = size;
        PackedSize = packedSize;
    }

    public PacArchive Archive { get; }

    /// <summary>Position in the archive's file table.</summary>
    public int Index { get; }

    /// <summary>File name as stored (Shift-JIS decoded), e.g. "movie04.png".</summary>
    public string Name { get; }

    /// <summary>Byte offset of the stored data from the start of the .pac file.</summary>
    public uint Offset { get; }

    /// <summary>Size once unpacked.</summary>
    public uint Size { get; }

    /// <summary>Size as stored in the archive.</summary>
    public uint PackedSize { get; }

    /// <summary>"game://Archive/name", e.g. "game://System/movie04.png".</summary>
    public string QualifiedPath => PacFileSystem.Scheme + Archive.Name + "/" + Name;

    public string Extension
    {
        get
        {
            int dot = Name.LastIndexOf('.');
            return dot >= 0 ? Name[dot..].ToLowerInvariant() : string.Empty;
        }
    }

    public byte[] ReadAllBytes() => Archive.Read(this);

    public override string ToString() => QualifiedPath;
}
