using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Users;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Utils.Extensions;

public static class IIdentifierReaderExtensions
{
    extension<TIdentifier, TEntity>(IEntityReader<TIdentifier, TEntity> reader)
    where TIdentifier : notnull
    where TEntity : class, IEntity<TIdentifier>
    {
        public async Task<TEntity> GetByIdAsync(
            UserContext userContext,
            TIdentifier identifier,
            CancellationToken cancellationToken
        )
        {
            var result = await reader.FindByIdAsync(userContext, identifier, cancellationToken);

            if (result is null)
                throw new EntityNotFoundException<TIdentifier, TEntity>(identifier);

            return result;
        }
    }
}
