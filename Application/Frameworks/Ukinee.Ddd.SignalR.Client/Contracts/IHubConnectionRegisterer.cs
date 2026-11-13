using Microsoft.AspNetCore.SignalR.Client;

namespace Ukinee.Ddd.SignalR.Client.Contracts;

public interface IHubConnectionRegisterer<THubTag>
{
    public void Register(HubConnection connection);
    public void Unregister(HubConnection connection);
}
