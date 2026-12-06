using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.Authorization;

public class AllowAllEntityAccessExpressionProvider<TIdentifier, TEntity> : IEntityAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    private static Task<Expression<Func<TEntity, bool>>> True { get; } = Task.FromResult<Expression<Func<TEntity, bool>>>(e => true);

    public Task<Expression<Func<TEntity, bool>>> GetCreateExpression(UserContext userContext) =>
        True;

    public Task<Expression<Func<TEntity, bool>>> GetReadExpression(UserContext userContext) =>
        True;

    public Task<Expression<Func<TEntity, bool>>> GetUpdateExpression(UserContext userContext) =>
        True;

    public Task<Expression<Func<TEntity, bool>>> GetDeleteExpression(UserContext userContext) =>
        True;
}

public class AllowAllEntityAccessTagger<TIdentifier, TEntity> : IEntityAccessTagger<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public IReadOnlyCollection<AccessTag> GetTags(TEntity entity)
    {
        return [new SimpleAccessTag(typeof(TEntity).Name)];
    }

    public IReadOnlyCollection<AccessTag> GetTags(UserContext user)
    {
        return [new SimpleAccessTag(typeof(TEntity).Name)];
    }
}
