using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.Authorization;

public static class EnsureHasAccessExtensions
{
    extension<TIdentifier, TEntity>(IEntityCreateAccessExpressionProvider<TIdentifier, TEntity> accessExpressionProvider)
    where TEntity : IEntity<TIdentifier>
    {
        public async Task EnsureAccess(UserContext userContext, IReadOnlyCollection<TEntity> entities)
        {
            var expression = await accessExpressionProvider.GetCreateExpression(userContext);

            var func = expression.Compile();

            var deniedAccess = entities.Where(entity => !func(entity)).ToList();

            if (deniedAccess.Count != 0)
            {
                throw new EntityCreationAccessDeniedException<TIdentifier, TEntity>(userContext, deniedAccess.Select(d => d.Identifier));
            }
        }
    }
}
