using MediatR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Extensions;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.UseCaseServices;

public class HardLocalRemover<TIdentifier, TEntity>(
    IEditableLocalRepository<TIdentifier, TEntity> repository,
    IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity> accessProvider,
    IPublisher publisher
) : ILocalEntityRemover<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public Task RemoveAsync(UserContext userContext, IReadOnlyCollection<TEntity> entities, CancellationToken cancellationToken)
    {
        if (entities.Count == 0)
            return Task.CompletedTask;

        var identifiers = entities
            .Select(e => e.Identifier)
            .Distinct()
            .ToArray();

        return RemoveAsync(userContext, identifiers, cancellationToken);
    }

    public async Task RemoveAsync(
        UserContext userContext,
        IReadOnlyCollection<TIdentifier> identifiers,
        CancellationToken cancellationToken
    )
    {
        if (identifiers.Count == 0)
            return;

        var access = await accessProvider.GetDeleteExpression(userContext);

        var removed = await repository.RemoveRange(identifiers, access, cancellationToken);

        if (removed.Count != identifiers.Count)
            throw new EntityNotFoundException<TIdentifier, TEntity>(identifiers);

        await publisher.PublishRemovedEvent<TIdentifier, TEntity>(userContext, removed, cancellationToken);
    }
}