using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Utils;
using Ukinee.Ddd.Local.Extensions.Authorization.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Implementations;

public abstract class ComplexEntityAccessExpressionProviderBase<TIdentifier, TEntity> : IEntityAccessExpressionProvider<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    protected const string ExpressionParameterName = DddExpressionFactory.ExpressionParameterName;

    public abstract Task<Expression<Func<TEntity, bool>>> GetCreateExpression(UserContext userContext);
    public abstract Task<Expression<Func<TEntity, bool>>> GetReadExpression(UserContext userContext);
    public abstract Task<Expression<Func<TEntity, bool>>> GetUpdateExpression(UserContext userContext);
    public abstract Task<Expression<Func<TEntity, bool>>> GetDeleteExpression(UserContext userContext);

#region Helpers
    public static Expression<Func<TEntity, bool>> Or(Expression<Func<TEntity, bool>> left, Expression<Func<TEntity, bool>> right) =>
        DddExpressionUtils.Or(left, right);

    public static Expression<Func<TEntity, bool>> And(Expression<Func<TEntity, bool>> left, Expression<Func<TEntity, bool>> right) =>
        DddExpressionUtils.And(left, right);

    public static Expression<Func<TEntity, bool>> UserGuidInIdentifierExpression(string guidPropertyName, UserContext userContext) =>
        DddExpressionFactory.UserGuidInIdentifierExpression<TEntity>(guidPropertyName, userContext);

    public static Expression<Func<TEntity, bool>> LoggedInExpression(UserContext userContext) =>
        DddExpressionFactory.LoggedInExpression<TEntity>(userContext);
#endregion
}
