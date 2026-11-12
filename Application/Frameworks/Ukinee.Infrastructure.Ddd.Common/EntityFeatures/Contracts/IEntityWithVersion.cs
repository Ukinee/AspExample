namespace Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;

public interface IEntityWithVersion
{
    public long GlobalVersion { get; }
    public int Cursor { get; }
}

public interface IEntityWithVersion<out TSelf> : IEntityWithVersion
{
    TSelf WithVersion(long version, int cursor);
}

public readonly record struct UpdatedVersionedEntry<TIdentifier>(TIdentifier Identifier, long GlobalVersion);
public readonly record struct UpdatedEntry<TIdentifier>(TIdentifier Identifier);

public readonly record struct SyncCursor(long GlobalVersion, int EntityCursor, int TombstoneCursor)
{
    public const int Start = -1;

    public static SyncCursor Init(long version) =>
        new SyncCursor(version, Start, Start);

    public const string Template = "{version}?entityCursor={entityCursor}&tombstoneCursor={tombstoneCursor}";

    public string ToTemplate()
    {
        return $"{GlobalVersion}?entityCursor={EntityCursor}&tombstoneCursor={TombstoneCursor}";
    }
}
