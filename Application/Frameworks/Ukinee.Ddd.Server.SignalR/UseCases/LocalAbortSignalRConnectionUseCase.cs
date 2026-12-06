using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.SignalR.Services;

namespace Ukinee.Ddd.Server.SignalR.UseCases;

public class LocalAbortSignalRConnectionUseCase(HubSessionStore hubSessionStore) : IAbortSignalRConnectionUseCase
{
    public Task Execute(string connectionId, CancellationToken cancellationToken)
    {
        hubSessionStore.AbortConnection(connectionId);

        return Task.CompletedTask;
    }
}
