using Microsoft.AspNetCore.SignalR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Common.Utils.Extensions;
using Ukinee.Ddd.SignalR.Common;
using Ukinee.Ddd.SignalR.Server.Contracts;

namespace Ukinee.Ddd.SignalR.Server.Services;

public abstract class SignalRSinkBase<TRequest, TIdentifier, TEntity, THub, TViewModel>(
    IHubContext<THub> hub,
    IRouteResolver<TIdentifier, TEntity, TRequest> routeResolver
) : ISignalRSink<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
where THub : Hub
{
    public virtual async Task NotifyCreation(IReadOnlyCollection<TEntity> entities) =>
        await NotifyGroups(entities, EntityEventType.Created, SignalRMethodNamesUtils.Created<TEntity>());

    public virtual async Task NotifyUpdate(IReadOnlyCollection<TEntity> entities) =>
        await NotifyGroups(entities, EntityEventType.Updated, SignalRMethodNamesUtils.Updated<TEntity>());

    public virtual async Task NotifyRemoval(IReadOnlyCollection<TEntity> entities) =>
        await NotifyGroups(entities, EntityEventType.Removed, SignalRMethodNamesUtils.Removed<TEntity>());

    private async Task NotifyGroups(IReadOnlyCollection<TEntity> entities, EntityEventType eventType, string method)
    {
        var groupsMap = entities.ToLookupMany(
            entity => routeResolver.GetGroupsForEntities(entity, eventType),
            ToViewModel
        );

        var sendTasks = groupsMap.Select(grouping => hub.Clients.Group(grouping.Key).SendAsync(method, grouping.ToList()));
        await Task.WhenAll(sendTasks);
    }

    protected abstract TViewModel ToViewModel(TEntity entity);
}

public class ImmediateUpdateSignalRSink<THub, TIdentifier, TEntity, TRequest>(
    IHubContext<THub> hub,
    IRouteResolver<TIdentifier, TEntity, TRequest> routeResolver
) : SignalRSinkBase<TRequest, TIdentifier, TEntity, THub, UpdatedEntry<TIdentifier>>(hub, routeResolver)
where TEntity : IEntity<TIdentifier>
where THub : Hub
{
    protected override UpdatedEntry<TIdentifier> ToViewModel(TEntity entity) =>
        new UpdatedEntry<TIdentifier>(entity.Identifier);
}