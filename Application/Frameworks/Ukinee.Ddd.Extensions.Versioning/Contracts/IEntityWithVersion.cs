namespace Ukinee.Ddd.Extensions.Versioning.Contracts;

public interface IEntityWithVersion
{
    public long GlobalVersion { get; }
    public int Cursor { get; }
}

public interface IEntityWithVersion<out TSelf> : IEntityWithVersion
{
    TSelf WithVersion(long version, int cursor);
}

public readonly record struct SyncCursor(long GlobalVersion, int EntityCursor, int TombstoneCursor)
{
    public static readonly SyncCursor Empty = Init(0);
    public const int Start = -1;

    public static SyncCursor Init(long version) =>
        new SyncCursor(version, Start, Start);

    public const string Template = "{version}?entityCursor={entityCursor}&tombstoneCursor={tombstoneCursor}";

    public string ToTemplate()
    {
        return $"{GlobalVersion}?entityCursor={EntityCursor}&tombstoneCursor={TombstoneCursor}";
    }
}

public readonly record struct UpdatedVersionedEntry<TIdentifier>(TIdentifier EntityIdentifier, long GlobalVersion);
