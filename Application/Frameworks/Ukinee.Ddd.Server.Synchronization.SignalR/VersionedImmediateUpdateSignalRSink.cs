using Microsoft.AspNetCore.SignalR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.SignalR.Services;

namespace Ukinee.Ddd.Server.Synchronization.SignalR;

public class VersionedImmediateUpdateSignalRSink<THub, TIdentifier, TEntity>(
    IHubContext<THub> hub,
    IEntityRouteResolver<TIdentifier, TEntity> entityRouteResolver
) : SignalRSinkBase<TIdentifier, TEntity, THub, UpdatedVersionedEntry<TIdentifier>>(hub, entityRouteResolver)
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where THub : Hub
{
    protected override UpdatedVersionedEntry<TIdentifier> ToViewModel(TEntity entity) =>
        new UpdatedVersionedEntry<TIdentifier>(entity.Identifier, entity.GlobalVersion);
}
