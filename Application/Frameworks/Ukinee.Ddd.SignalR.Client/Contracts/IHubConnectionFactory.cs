using Microsoft.AspNetCore.SignalR.Client;

namespace Ukinee.Ddd.SignalR.Client.Contracts;

public interface IHubConnectionFactory<THubTag>
{
    public HubConnection Create();
}
