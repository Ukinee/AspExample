using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Implementations;

public class AggregatingEntityAccessExpressionProvider<TIdentifier, TEntity>(AuthorizationPolicy<TIdentifier, TEntity> policyDefinition)
    : IEntityAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public Task<Expression<Func<TEntity, bool>>> GetCreateExpression(UserContext userContext)
    {
        return Task.FromResult(policyDefinition.CreateFactory.Invoke(userContext));
    }

    public Task<Expression<Func<TEntity, bool>>> GetReadExpression(UserContext userContext)
    {
        return Task.FromResult(policyDefinition.ReadFactory.Invoke(userContext));
    }

    public Task<Expression<Func<TEntity, bool>>> GetUpdateExpression(UserContext userContext)
    {
        return Task.FromResult(policyDefinition.UpdateFactory.Invoke(userContext));
    }

    public Task<Expression<Func<TEntity, bool>>> GetDeleteExpression(UserContext userContext)
    {
        return Task.FromResult(policyDefinition.DeleteFactory.Invoke(userContext));
    }
}
