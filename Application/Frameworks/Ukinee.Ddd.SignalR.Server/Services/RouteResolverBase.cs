using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.SignalR.Server.Services;

public abstract class RouteResolverBase<TIdentifier, TEntity, TRequest> :
    IRequestRouteResolver<TIdentifier, TEntity, TRequest>,
    IEntityRouteResolver<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    private readonly List<Func<UserContext, TRequest, IEnumerable<string>?>> _requestRules = new();
    private readonly List<Func<TEntity, EntityEventType, IEnumerable<string>?>> _entityRules = new();

    protected void RequestRule(Func<TRequest, IEnumerable<string>?> rule) =>
        _requestRules.Add((_, request) => rule.Invoke(request));

    protected void RequestRule(Func<UserContext, TRequest, IEnumerable<string>?> rule) =>
        _requestRules.Add(rule);

    protected void EntityRule(Func<TEntity, EntityEventType, IEnumerable<string>?> rule) =>
        _entityRules.Add(rule);

    protected void EntityRule(Func<TEntity, IEnumerable<string>?> rule) =>
        _entityRules.Add((e, _) => rule(e));

    public virtual IEnumerable<string> GetGroupsForRequest(TRequest request, UserContext userContext)
    {
        var groups = new HashSet<string>();

        foreach (var rule in _requestRules)
        {
            var keys = rule.Invoke(userContext, request);

            if (keys == null)
                continue;

            foreach (var key in keys)
                groups.Add(key);
        }

        return groups;
    }

    public virtual IEnumerable<string> GetGroupsForEntities(TEntity identifier, EntityEventType eventType)
    {
        var groups = new HashSet<string>();

        foreach (var rule in _entityRules)
        {
            var keys = rule.Invoke(identifier, eventType);

            if (keys == null)
                continue;

            foreach (var key in keys)
                groups.Add(key);
        }

        return groups;
    }
}
