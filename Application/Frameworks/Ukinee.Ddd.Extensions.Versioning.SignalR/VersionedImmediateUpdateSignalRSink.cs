using Microsoft.AspNetCore.SignalR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.Extensions.Versioning.SignalR;

public class VersionedImmediateUpdateSignalRSink<THub, TIdentifier, TEntity, TRequest>(
    IHubContext<THub> hub,
    IRouteResolver<TIdentifier, TEntity, TRequest> routeResolver
) : SignalRSinkBase<TRequest, TIdentifier, TEntity, THub, UpdatedVersionedEntry<TIdentifier>>(hub, routeResolver)
where TEntity : IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where THub : Hub
{
    protected override UpdatedVersionedEntry<TIdentifier> ToViewModel(TEntity entity) =>
        new UpdatedVersionedEntry<TIdentifier>(entity.Identifier, entity.GlobalVersion);
}
