using System.Linq.Expressions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Server.Storage.Authorization.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.Storage.Authorization.Utils;

public class AuthExpressionFactory
{
    public static bool IsPublicRead<TEntity>() =>
        PublicReadFilter<TEntity>.Applies;

    public static Expression<Func<TEntity, bool>> PublicRead<TEntity>() =>
        PublicReadFilter<TEntity>.Filter;

    public static Expression<Func<TEntity, bool>> SharedWithUserExpression<TEntity>(UserContext userContext)
    where TEntity : IEntity
    {
        throw new NotImplementedException();
    }

    public static bool HasSharedAccess<TEntity>()
    where TEntity : IEntity
    {
        throw new NotImplementedException();
    }
}

internal static class PublicReadFilter<TEntity>
{
    public static readonly bool Applies = typeof(TEntity)
        .GetInterfaces()
        .Any(i => i.IsGenericType
                  && i.GetGenericTypeDefinition() == typeof(IEntityWithPublicRead<>)
        );

    public static Expression<Func<TEntity, bool>> Filter {
        get
        {
            if (!Applies)
            {
                throw new InvalidOperationException(
                    $"Cannot build public-read filter for {typeof(TEntity)}: " +
                    $"it does not implement {typeof(IEntityWithPublicRead<TEntity>).Name}."
                );
            }

            return field ??= CreateFilter();
        }
    }

    private static Expression<Func<TEntity, bool>> CreateFilter()
    {
        var p = Expression.Parameter(typeof(TEntity), "x");
        var prop = Expression.Property(p, nameof(IEntityWithPublicRead<>.IsAvailableForPublicRead));
        var body = Expression.Equal(prop, Expression.Constant(true));

        return Expression.Lambda<Func<TEntity, bool>>(body, p);
    }
}
