using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.Storage.Authorization.Implementations;

public class PolicyEntityAccessExpressionProvider<TIdentifier, TEntity>(AuthorizationPolicy<TIdentifier, TEntity> policyDefinition)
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
