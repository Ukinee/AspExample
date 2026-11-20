using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Local.Extensions.Authorization.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Implementations;

public class AggregatingEntityAccessExpressionProvider<TIdentifier, TEntity>(
    IEntityReadAccessExpressionProvider<TIdentifier, TEntity> readAccessExpression,
    IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity> updateAccessExpression,
    IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity> deleteAccessExpression,
    IEntityCreateAccessExpressionProvider<TIdentifier, TEntity> createAccessExpression
) : IEntityAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public Task<Expression<Func<TEntity, bool>>> GetCreateExpression(UserContext userContext)
    {
        return createAccessExpression.GetCreateExpression(userContext);
    }

    public Task<Expression<Func<TEntity, bool>>> GetReadExpression(UserContext userContext)
    {
        return readAccessExpression.GetReadExpression(userContext);
    }

    public Task<Expression<Func<TEntity, bool>>> GetUpdateExpression(UserContext userContext)
    {
        return updateAccessExpression.GetUpdateExpression(userContext);
    }

    public Task<Expression<Func<TEntity, bool>>> GetDeleteExpression(UserContext userContext)
    {
        return deleteAccessExpression.GetDeleteExpression(userContext);
    }
}
