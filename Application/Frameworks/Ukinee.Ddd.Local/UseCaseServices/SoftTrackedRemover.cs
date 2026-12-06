using MediatR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Common.EventBuses.Extensions;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.EfCore.SoftDeletion.UseCaseServices;

public sealed class SoftTrackedRemover<TIdentifier, TEntity>(
    IEditableLocalRepository<TIdentifier, TEntity> repository,
    IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity> accessValidator,
    IPublisher publisher,
    TimeProvider timeProvider
) : ILocalEntityRemover<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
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

        var now = timeProvider.GetUtcNow();
        var access = await accessValidator.GetDeleteExpression(userContext);

        var removed = await repository.UpdateManyByIdAsync(
            identifiers,
            access,
            (_, old) => old.Delete(now),
            cancellationToken
        );

        if (removed.Count != identifiers.Count)
            throw new EntityNotFoundException<TIdentifier, TEntity>(identifiers);

        await publisher.PublishRemovedEvent<TIdentifier, TEntity>(userContext, removed.Select(e => e.Updated).ToList(), cancellationToken);
    }
}
