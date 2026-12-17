using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.SignalR;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.SignalR.Services;

public sealed class HubService<TIdentifier, TEntity, TRequest>(
    ILogger<HubService<TIdentifier, TEntity, TRequest>> logger,
    ISignalRConnectionStateStore store,
    IServiceScopeFactory scopeFactory
) : IHubService<TIdentifier, TEntity, TRequest>
where TEntity : IEntity<TIdentifier>
where TRequest : ISignalRSubscribeRequest
{
    public async Task Subscribe(Hub hub, UserContext userContext, TRequest request)
    {
        if (!store.TryGet(hub.Context.ConnectionId, out var connectionState))
        {
            hub.Context.Abort();
            return;
        }

        if (connectionState.GroupsBySubscription.ContainsKey(request.Identifier))
            return;

        using var scope = scopeFactory.CreateScope();

        var accessValidator = scope.ServiceProvider.GetRequiredService<ISignalRAccessValidator<TRequest>>();
        var requestRouteResolver = scope.ServiceProvider.GetRequiredService<IRequestRouteResolver<TIdentifier, TEntity, TRequest>>();

        if (!await accessValidator.ValidateAccess(request, userContext))
            throw new HubException("Forbidden: You don't have access to this resource.");

        logger.LogInformation("Subscribing {UserContextGuid} to {Name}", userContext.Guid, typeof(TEntity).Name);

        var groups = requestRouteResolver.GetGroupsForRequest(request, userContext).ToList();

        connectionState.GroupsBySubscription.TryAdd(request.Identifier, groups.ToHashSet());

        foreach (var group in groups)
        {
            await hub.Groups.AddToGroupAsync(hub.Context.ConnectionId, group);
        }
    }

    public async Task Unsubscribe(Hub hub, UserContext userContext, Guid requestGuid)
    {
        logger.LogInformation("Unsubscribing {UserContextGuid} from {Name}", userContext.Guid, typeof(TEntity).Name);

        if (!store.TryGet(hub.Context.ConnectionId, out var connectionState))
        {
            hub.Context.Abort();
            return;
        }

        if (!connectionState.GroupsBySubscription.TryRemove(requestGuid, out var groups))
            return;

        foreach (var pair in connectionState.GroupsBySubscription.Where(x => x.Key != requestGuid))
            groups.ExceptWith(pair.Value);

        foreach (var group in groups)
        {
            await hub.Groups.RemoveFromGroupAsync(hub.Context.ConnectionId, group);
        }
    }
}
