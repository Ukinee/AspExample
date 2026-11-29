using Ukinee.Ddd.Common.Entities;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.SignalR.Server.Contracts;

public interface IEntityRouteResolver<in TIdentifier, in TEntity>
where TEntity : IEntity<TIdentifier>
{
    public IEnumerable<string> GetGroupsForEntities(TEntity entity);
}

public interface IRequestRouteResolver<in TIdentifier, in TEntity, in TRequest>
where TEntity : IEntity<TIdentifier>
{
    public IEnumerable<string> GetGroupsForRequest(TRequest request, UserContext userContext);
}
