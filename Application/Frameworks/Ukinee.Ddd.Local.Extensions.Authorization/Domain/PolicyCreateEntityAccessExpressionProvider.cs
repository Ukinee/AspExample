using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Local.Extensions.Authorization.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Domain;

public class PolicyCreateEntityAccessExpressionProvider<TIdentifier, TEntity>(AuthorizationPolicy<TIdentifier, TEntity> policyDefinition)
    : IEntityCreateAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public async Task<Expression<Func<TEntity, bool>>> GetCreateExpression(UserContext userContext)
    {
        return policyDefinition.CreateFactory.Invoke(userContext);
    }
}

public class PolicyReadEntityAccessExpressionProvider<TIdentifier, TEntity>(AuthorizationPolicy<TIdentifier, TEntity> policyDefinition)
    : IEntityReadAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public async Task<Expression<Func<TEntity, bool>>> GetReadExpression(UserContext userContext)
    {
        return policyDefinition.ReadFactory.Invoke(userContext);
    }
}

public class PolicyUpdateEntityAccessExpressionProvider<TIdentifier, TEntity>(AuthorizationPolicy<TIdentifier, TEntity> policyDefinition)
    : IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public async Task<Expression<Func<TEntity, bool>>> GetUpdateExpression(UserContext userContext)
    {
        return policyDefinition.UpdateFactory.Invoke(userContext);
    }
}

public class PolicyDeleteEntityAccessExpressionProvider<TIdentifier, TEntity>(AuthorizationPolicy<TIdentifier, TEntity> policyDefinition)
    : IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public async Task<Expression<Func<TEntity, bool>>> GetDeleteExpression(UserContext userContext)
    {
        return policyDefinition.DeleteFactory.Invoke(userContext);
    }
}
