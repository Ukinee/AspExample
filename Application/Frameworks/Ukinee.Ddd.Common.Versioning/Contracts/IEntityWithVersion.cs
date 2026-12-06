namespace Ukinee.Ddd.Common.Versioning.Contracts;

public interface IEntityWithVersion
{
    public long GlobalVersion { get; }
    public int Cursor { get; }
}

public interface IEntityWithVersion<out TSelf> : IEntityWithVersion
{
    TSelf WithVersion(long version, int cursor);
}

public readonly record struct UpdatedVersionedEntry<TIdentifier>(TIdentifier EntityIdentifier, long GlobalVersion);
