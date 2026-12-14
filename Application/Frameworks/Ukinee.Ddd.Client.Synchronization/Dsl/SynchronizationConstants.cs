using Ukinee.Ddd.Client.Synchronization.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public static class SynchronizationConstants
{
    public const string Description = $"Synchronisation expects 3 required services: "
                                      + $"{nameof(ISyncTarget<,,>)}, "
                                      + $"{nameof(ICatchUpService<,>)}, "
                                      + $"{nameof(IEntityResyncService<,,>)} "
                                      + $"and an optional service that calls {nameof(ICatchUpService<,>)}. "
                                      + $"For example timer based or SignalR based.";
}
