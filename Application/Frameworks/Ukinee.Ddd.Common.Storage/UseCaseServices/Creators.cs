using FluentValidation;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.EventBuses.Extensions;
using Ukinee.Ddd.Common.Storage.Authorization;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.UseCaseServices;

public class LocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>(
    IEntityEnsureExistsIdentifierFactory<TIdentifier, TEntity, TCreatePayload> identifierFactory,
    IEntityReader<TIdentifier, TEntity> reader,
    IEntityCreator<TEntity, TCreatePayload> creator
) : ILocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public async Task<TEntity> GetOrCreateAsync(UserContext userContext, TCreatePayload payload, CancellationToken cancellationToken)
    {
        var identifier = identifierFactory.CreateIdentifier(userContext, payload);

        var existing = await reader.FindByIdAsync(userContext, identifier, cancellationToken);

        if (existing != null)
            return existing;

        return await creator.CreateAsync(userContext, payload, cancellationToken);
    }

    public async Task<IReadOnlyCollection<TEntity>> GetOrCreateAsync(
        UserContext userContext,
        IReadOnlyCollection<TCreatePayload> payloads,
        CancellationToken cancellationToken
    )
    {
        var payloadsDict = payloads.ToDictionary(p => identifierFactory.CreateIdentifier(userContext, p));

        var existing = await reader
            .FindManyByIdAsync(userContext, payloadsDict.Keys, cancellationToken)
            .ToListAsync(cancellationToken);

        var missingIdentifiers = payloadsDict.Keys.Except(existing.Select(p => p.Identifier));
        var requests = missingIdentifiers.Select(id => payloadsDict[id]).ToList();

        var created = await creator.CreateAsync(userContext, requests, cancellationToken);

        return existing.Concat(created).ToList();
    }
}

public abstract class LocalEntityCreatorBase<TIdentifier, TEntity, TCreatePayload>(
    IEditableLocalRepository<TIdentifier, TEntity> repository,
    IValidator<IEnumerable<TCreatePayload>> validationService,
    IEntityCreateAccessExpressionProvider<TIdentifier, TEntity> accessProvider,
    INotificationDispatcher publisher
) : ILocalEntityCreator<TEntity, TCreatePayload>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public async Task<TEntity> CreateAsync(UserContext userContext, TCreatePayload payload, CancellationToken cancellationToken)
    {
        var result = await CreateAsync(userContext, [payload], cancellationToken);

        return result.Single();
    }

    public async Task<IReadOnlyCollection<TEntity>> CreateAsync(
        UserContext userContext,
        IReadOnlyCollection<TCreatePayload> payloads,
        CancellationToken cancellationToken
    )
    {
        await validationService.ValidateAndThrowAsync(payloads, cancellationToken);

        List<TEntity> result = new List<TEntity>(payloads.Count);

        foreach (var payload in payloads)
            result.Add(await CreateInternal(userContext, payload, cancellationToken));

        await accessProvider.EnsureAccess(userContext, result);

        await repository.AddRange(result, cancellationToken);
        await publisher.PublishCreatedEvent<TIdentifier, TEntity>(userContext, result, cancellationToken);

        return result;
    }

    protected abstract ValueTask<TEntity> CreateInternal(UserContext userContext, TCreatePayload payload, CancellationToken cancellationToken);
}

public class FactoryLocalEntityCreator<TIdentifier, TEntity, TCreatePayload>(
    ICreateEntityFactory<TCreatePayload, TEntity> factory,
    IValidator<IEnumerable<TCreatePayload>> validationService,
    IEditableLocalRepository<TIdentifier, TEntity> repository,
    IEntityCreateAccessExpressionProvider<TIdentifier, TEntity> accessProvider,
    INotificationDispatcher publisher
) : LocalEntityCreatorBase<TIdentifier, TEntity, TCreatePayload>(repository, validationService, accessProvider, publisher)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    protected override ValueTask<TEntity> CreateInternal(UserContext userContext, TCreatePayload payload, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(factory.Create(userContext, payload));
    }
}

public class AsyncFactoryLocalEntityCreator<TIdentifier, TEntity, TCreatePayload>(
    IEntityAsyncCreateFactory<TCreatePayload, TEntity> factory,
    IValidator<IEnumerable<TCreatePayload>> validationService,
    IEditableLocalRepository<TIdentifier, TEntity> repository,
    IEntityCreateAccessExpressionProvider<TIdentifier, TEntity> accessProvider,
    INotificationDispatcher publisher
) : LocalEntityCreatorBase<TIdentifier, TEntity, TCreatePayload>(repository, validationService, accessProvider, publisher)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    protected override ValueTask<TEntity> CreateInternal(UserContext userContext, TCreatePayload payload, CancellationToken cancellationToken)
    {
        return factory.CreateAsync(userContext, payload, cancellationToken);
    }
}
