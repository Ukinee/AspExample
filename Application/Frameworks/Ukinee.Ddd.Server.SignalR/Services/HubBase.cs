using Microsoft.AspNetCore.SignalR;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Users.Domain.Models.Contracts;

namespace Ukinee.Ddd.Server.SignalR.Services;

public abstract class HubBase(
    IUserContextProvider userContextProvider,
    ISignalRConnectionStateStore connectionStateStore,
    HubSessionStore hubSessionStore
) : Hub
{
    public override Task OnConnectedAsync()
    {
        var ctx = userContextProvider.GetActiveUserContext();

        connectionStateStore.GetOrCreate(Context.ConnectionId, ctx);
        hubSessionStore.RegisterConnection(Context.ConnectionId, () => Context.Abort());

        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        connectionStateStore.Remove(Context.ConnectionId);
        hubSessionStore.UnregisterConnection(Context.ConnectionId);

        return base.OnDisconnectedAsync(exception);
    }
}
