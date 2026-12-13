namespace Nexas.Pac;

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

    public int Index { get; }

    public string Name { get; }

    public uint Offset { get; }

    public uint Size { get; }

    public uint PackedSize { get; }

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
