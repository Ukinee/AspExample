using Microsoft.AspNetCore.SignalR.Client;
using Ukinee.Ddd.Client.SignalR.Services;
using Ukinee.Ddd.Common.SignalR;

namespace Ukinee.Ddd.Client.SignalR.Contracts;

public interface INotificationClient<THubTag>
{
    public HubConnectionState State { get; }

    public void RegisterHandler(); // to connect?
    public void UnregisterHandler();

    public Task<SubscriptionIdentifier> SubscribeAsync<TEntity, TPayload>(TPayload payload)
    where TPayload : ISignalRSubscribeRequest;

    public Task UnsubscribeAsync<TEntity>(SubscriptionIdentifier subscriptionIdentifier);

    public Task ConnectAsync(CancellationToken cancellationToken);
    public Task DisconnectAsync(CancellationToken cancellationToken);
}