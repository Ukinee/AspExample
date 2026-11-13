using Microsoft.AspNetCore.SignalR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Common.Utils.Extensions;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Common;

namespace Ukinee.Ddd.SignalR.Server.Services;

public abstract class SignalRSinkBase<TRequest, TIdentifier, TEntity, THub, TViewModel>(
    IHubContext<THub> hub,
    IRouteResolver<TIdentifier, TEntity, TRequest> routeResolver
) : ISignalRSink<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
where THub : Hub
{
    public async Task NotifyCreation(IReadOnlyCollection<TEntity> entities) =>
        await NotifyGroups(entities, EntityEventType.Created, SignalRMethodNamesUtils.Created<TEntity>());

    public async Task NotifyUpdate(IReadOnlyCollection<TEntity> entities) =>
        await NotifyGroups(entities, EntityEventType.Updated, SignalRMethodNamesUtils.Updated<TEntity>());

    public async Task NotifyRemoval(IReadOnlyCollection<TEntity> entities) =>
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

public class ImmediateSignalRSink<TRequest, TIdentifier, TEntity, THub>(
    IHubContext<THub> hub,
    IRouteResolver<TIdentifier, TEntity, TRequest> routeResolver
) : SignalRSinkBase<TRequest, TIdentifier, TEntity, THub, UpdatedEntry<TIdentifier>>(hub, routeResolver)
where TEntity : IEntity<TIdentifier>
where THub : Hub
{
    protected override UpdatedEntry<TIdentifier> ToViewModel(TEntity entity) =>
        new UpdatedEntry<TIdentifier>(entity.Identifier);
}

public class VersionedImmediateSignalRSink<TRequest, TIdentifier, TEntity, THub>(
    IHubContext<THub> hub,
    IRouteResolver<TIdentifier, TEntity, TRequest> routeResolver
) : SignalRSinkBase<TRequest, TIdentifier, TEntity, THub, UpdatedVersionedEntry<TIdentifier>>(hub, routeResolver)
where TEntity : IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where THub : Hub
{
    protected override UpdatedVersionedEntry<TIdentifier> ToViewModel(TEntity entity) =>
        new UpdatedVersionedEntry<TIdentifier>(entity.Identifier, entity.GlobalVersion);
}
