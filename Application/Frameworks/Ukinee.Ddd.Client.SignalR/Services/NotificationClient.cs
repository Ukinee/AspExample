using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Client.SignalR.Contracts;
using Ukinee.Ddd.Common.SignalR;

namespace Ukinee.Ddd.Client.SignalR.Services;

public readonly record struct SubscriptionIdentifier(Guid Guid);

public class NotificationClient<THubTag> : INotificationClient<THubTag>, IAsyncDisposable
{
    private readonly HubConnection _connection;
    private readonly ConcurrentDictionary<SubscriptionIdentifier, Func<Task>> _subscriptions = [];
    private readonly ILogger<NotificationClient<THubTag>> _logger;
    private readonly IEnumerable<IHubConnectionRegisterer<THubTag>> _registerers;

    public NotificationClient(
        ILogger<NotificationClient<THubTag>> logger,
        IEnumerable<IHubConnectionRegisterer<THubTag>> registerers,
        IHubConnectionFactory<THubTag> factory
    )
    {
        _logger = logger;
        _registerers = registerers;
        _connection = factory.Create();

        _connection.Reconnected += OnReconnected;
    }

    public HubConnectionState State => _connection.State;

    public void RegisterHandler()
    {
        foreach (var registerer in _registerers)
            registerer.Register(_connection);
    }

    public void UnregisterHandler()
    {
        foreach (var registerer in _registerers)
            registerer.Unregister(_connection);
    }

    public async Task<SubscriptionIdentifier> SubscribeAsync<TEntity, TPayload>(TPayload payload)
    where TPayload : ISignalRSubscribeRequest
    {
        var method = SignalRMethodNamesUtils.Subscribe<TEntity>();

        var identifier = new SubscriptionIdentifier(payload.Identifier);

        _subscriptions[identifier] = Subscribe;

        await Subscribe();

        return identifier;

        Task Subscribe() =>
            _connection.InvokeAsync(method, payload);
    }

    public async Task UnsubscribeAsync<TEntity>(SubscriptionIdentifier subscriptionIdentifier)
    {
        var method = SignalRMethodNamesUtils.Unsubscribe<TEntity>();

        await _connection.InvokeAsync(method, subscriptionIdentifier.Guid);

        _subscriptions.TryRemove(subscriptionIdentifier, out _);
    }

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        if (State == HubConnectionState.Disconnected)
        {
            await _connection.StartAsync(cancellationToken);
        }
    }

    public async Task DisconnectAsync(CancellationToken cancellationToken)
    {
        if (State != HubConnectionState.Disconnected)
        {
            await _connection.StopAsync(cancellationToken);
        }
    }

    public async ValueTask DisposeAsync()
    {
        _connection.Reconnected -= OnReconnected;

        await _connection.DisposeAsync();
    }

    async Task OnReconnected(string? connectionId)
    {
        foreach (var restore in _subscriptions.Values)
        {
            try
            {
                await restore();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring SignalR subscriptions");
            }
        }
    }
}
