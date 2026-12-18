using FluentValidation;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.EventBuses.Extensions;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.UseCaseServices;

public class LocalEntityDeltaUpdater<TIdentifier, TEntity>(
    IEditableLocalRepository<TIdentifier, TEntity> repository,
    IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity> accessProvider,
    INotificationDispatcher publisher
) : ILocalEntityDeltaUpdater<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public async Task<TEntity> Update(
        UserContext userContext,
        TIdentifier identifier,
        Func<TEntity, TEntity> updateFactory,
        CancellationToken cancellationToken
    )
    {
        var filter = await accessProvider.GetUpdateExpression(userContext);

        var result = await repository.UpdateByIdAsync(
            identifier,
            filter,
            updateFactory,
            cancellationToken
        );

        if (result is null)
            throw new EntityNotFoundException<TIdentifier, TEntity>(identifier);

        await publisher.PublishUpdatedEvent<TIdentifier, TEntity>(userContext, [result], cancellationToken);

        return result.Updated;
    }
}

public class LocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>(
    IEditableLocalRepository<TIdentifier, TEntity> repository,
    IValidator<IEnumerable<TUpdatePayload>> validationService,
    IUpdateEntityFactory<TUpdatePayload, TEntity> factory,
    IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity> accessProvider,
    INotificationDispatcher publisher
) : ILocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public async Task<TEntity> UpdateAsync(
        UserContext userContext,
        TIdentifier identifier,
        TUpdatePayload payload,
        CancellationToken cancellationToken
    )
    {
        await validationService.ValidateAndThrowAsync([payload], cancellationToken);

        var filter = await accessProvider.GetUpdateExpression(userContext);

        var result = await repository.UpdateByIdAsync(
            identifier,
            filter,
            old => factory.Update(userContext, old, payload),
            cancellationToken
        );

        if (result is null)
            throw new EntityNotFoundException<TIdentifier, TEntity>(identifier);

        await publisher.PublishUpdatedEvent<TIdentifier, TEntity>(userContext, [result], cancellationToken);

        return result.Updated;
    }

    public async Task<IReadOnlyCollection<TEntity>> UpdateAsync(
        UserContext userContext,
        IReadOnlyCollection<UpdateEntityRequest<TIdentifier, TUpdatePayload>> payloads,
        CancellationToken cancellationToken
    )
    {
        if (payloads.Count == 0)
            return Array.Empty<TEntity>();

        await validationService.ValidateAndThrowAsync(payloads.Select(d => d.Payload), cancellationToken);

        var payloadById = payloads.ToDictionary(p => p.Identifier, p => p.Payload);
        var identifiers = payloadById.Keys.ToArray();

        var filter = await accessProvider.GetUpdateExpression(userContext);

        var results = await repository.UpdateManyByIdAsync(
            identifiers,
            filter,
            (id, old) => factory.Update(userContext, old, payloadById[id]),
            cancellationToken
        );

        if (results.Count != identifiers.Length)
        {
            var missing = identifiers
                .Except(results.Select(r => r.Updated.Identifier))
                .ToArray();

            throw new EntityNotFoundException<TIdentifier, TEntity>(missing);
        }

        await publisher.PublishUpdatedEvent<TIdentifier, TEntity>(userContext, results, cancellationToken);

        return results.Select(r => r.Updated).ToArray();
    }
}
