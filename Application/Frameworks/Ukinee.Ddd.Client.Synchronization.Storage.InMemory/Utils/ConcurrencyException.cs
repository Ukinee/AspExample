namespace Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Utils;

public class ConcurrencyException : Exception
{
    public long ExpectedVersion { get; }
    public long CurrentVersion { get; }

    public ConcurrencyException(object identifier, long expectedVersion, long currentVersion) : base(
        $"Entity with identifier {identifier} was changed. Expected version {expectedVersion}, current version {currentVersion}"
    )
    {
        ExpectedVersion = expectedVersion;
        CurrentVersion = currentVersion;
    }
}
