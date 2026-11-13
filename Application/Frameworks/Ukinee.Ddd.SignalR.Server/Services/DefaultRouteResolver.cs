using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Local.Authorization.Contracts;
using Ukinee.Ddd.SignalR.Server.Contracts;

namespace Ukinee.Ddd.SignalR.Server.Services;

public class DefaultRouteResolver<TTag, TIdentifier, TEntity, TRequest> : RouteResolverBase<TTag, TIdentifier, TEntity, TRequest>
where TRequest : ISignalRSubscribeRequest
where TEntity : IEntity<TIdentifier>
{
    public DefaultRouteResolver(IAccessTagger<TIdentifier, TEntity> accessPolicy)
    {
        var prefix = AccessTagPrefix<TTag, TEntity>.Feature("SignalR");
        
        RequestRule((userContext, _) => accessPolicy.GetTags(userContext).Select(tag => tag.ToGroupKey(prefix)));
        EntityRule(entity => accessPolicy.GetTags(entity).Select(tag => tag.ToGroupKey(prefix)));
    }
}
