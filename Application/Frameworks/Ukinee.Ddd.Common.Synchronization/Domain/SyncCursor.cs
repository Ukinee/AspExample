namespace Ukinee.Ddd.Common.Synchronization.Domain;

public readonly record struct SyncCursor(long GlobalVersion, int EntityCursor, int TombstoneCursor)
{
    public static readonly SyncCursor Empty = InitNotSeen(0);
    public const int Start = -1;

    public static SyncCursor InitNotSeen(long globalVersion) =>
        new SyncCursor(globalVersion, Start, Start);

    public static SyncCursor InitSeen(long globalVersion) =>
        new SyncCursor(globalVersion, int.MaxValue, int.MaxValue);

    public const string Template = "{version}";

    public string ToTemplate()
    {
        return $"{GlobalVersion}?entityCursor={EntityCursor}&tombstoneCursor={TombstoneCursor}";
    }
}
