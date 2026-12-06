using Microsoft.AspNetCore.SignalR.Client;

namespace Ukinee.Ddd.Client.SignalR.Contracts;

public interface IHubConnectionRegisterer<THubTag>
{
    public void Register(HubConnection connection);
    public void Unregister(HubConnection connection);
}
