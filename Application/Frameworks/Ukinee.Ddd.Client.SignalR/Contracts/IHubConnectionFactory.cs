using Microsoft.AspNetCore.SignalR.Client;

namespace Ukinee.Ddd.Client.SignalR.Contracts;

public interface IHubConnectionFactory<THubTag>
{
    public HubConnection Create();
}
