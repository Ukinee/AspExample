namespace Ukinee.Ddd.Common.Synchronization.Domain;

public readonly record struct SyncCursor(long GlobalVersion, int EntityCursor, int TombstoneCursor)
{
    public static readonly SyncCursor Empty = Init(0);
    public const int Start = -1;

    public static SyncCursor Init(long version) =>
        new SyncCursor(version, Start, Start);

    public const string Template = "{version:long}";

    public string ToTemplate()
    {
        return $"{GlobalVersion}?entityCursor={EntityCursor}&tombstoneCursor={TombstoneCursor}";
    }
}
