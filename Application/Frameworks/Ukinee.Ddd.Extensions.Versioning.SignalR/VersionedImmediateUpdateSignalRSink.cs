using Microsoft.AspNetCore.SignalR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.Extensions.Versioning.SignalR;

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
