using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.SignalR.Server.UseCases;

public class LocalAbortSignalRConnectionUseCase(HubSessionStore hubSessionStore) : IAbortSignalRConnectionUseCase
{
    public Task Execute(string connectionId, CancellationToken cancellationToken)
    {
        hubSessionStore.AbortConnection(connectionId);

        return Task.CompletedTask;
    }
}
