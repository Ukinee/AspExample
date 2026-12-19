using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.Authorization;

public class DenyAllEntityAccessExpressionProvider<TIdentifier, TEntity> : IEntityAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    private static Task<Expression<Func<TEntity, bool>>> False { get; } = Task.FromResult<Expression<Func<TEntity, bool>>>(e => false);

    public Task<Expression<Func<TEntity, bool>>> GetCreateExpression(UserContext userContext) =>
        False;

    public Task<Expression<Func<TEntity, bool>>> GetReadExpression(UserContext userContext) =>
        False;

    public Task<Expression<Func<TEntity, bool>>> GetUpdateExpression(UserContext userContext) =>
        False;

    public Task<Expression<Func<TEntity, bool>>> GetDeleteExpression(UserContext userContext) =>
        False;
}

public class DenyAllEntityAccessTagger<TIdentifier, TEntity> : IEntityAccessTagger<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public IReadOnlyCollection<AccessTag> GetTags(TEntity entity)
    {
        return [];
    }

    public IReadOnlyCollection<AccessTag> GetTags(UserContext user)
    {
        return [];
    }
}
