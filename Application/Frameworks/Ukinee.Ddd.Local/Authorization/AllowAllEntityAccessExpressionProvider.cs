using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.Authorization;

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