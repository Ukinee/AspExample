using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.UseCaseServices.Decorators;

public abstract class TransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>(
    IUnitOfWorkProvider uowProvider,
    IEntityCreator<TEntity, TCreatePayload> inner
) : IEntityCreator<TEntity, TCreatePayload>
where TEntity : IEntity
{
    public Task<TEntity> CreateAsync(UserContext userContext, TCreatePayload payload, CancellationToken cancellationToken)
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.CreateAsync(userContext, payload, cancellationToken);
    }

    public Task<IReadOnlyCollection<TEntity>> CreateAsync(
        UserContext userContext,
        IReadOnlyCollection<TCreatePayload> payloads,
        CancellationToken cancellationToken
    )
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.CreateAsync(userContext, payloads, cancellationToken);
    }
}

public abstract class TransactionThrowingUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>(
    IUnitOfWorkProvider uowProvider,
    IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload> inner
) : IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public Task<TEntity> UpdateAsync(UserContext userContext, TIdentifier identifier, TUpdatePayload payload, CancellationToken cancellationToken)
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.UpdateAsync(userContext, identifier, payload, cancellationToken);
    }

    public Task<IReadOnlyCollection<TEntity>> UpdateAsync(
        UserContext userContext,
        IReadOnlyCollection<UpdateEntityRequest<TIdentifier, TUpdatePayload>> payloads,
        CancellationToken cancellationToken
    )
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.UpdateAsync(userContext, payloads, cancellationToken);
    }
}

public abstract class TransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>(
    IUnitOfWorkProvider uowProvider,
    IEntityRemover<TIdentifier, TEntity> inner
) : IEntityRemover<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public Task RemoveAsync(UserContext userContext, IReadOnlyCollection<TEntity> entities, CancellationToken cancellationToken)
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.RemoveAsync(userContext, entities, cancellationToken);
    }

    public Task RemoveAsync(UserContext userContext, IReadOnlyCollection<TIdentifier> identifiers, CancellationToken cancellationToken)
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.RemoveAsync(userContext, identifiers, cancellationToken);
    }
}

public abstract class TransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>(
    IUnitOfWorkProvider uowProvider,
    IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload> inner
) : IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public Task<TEntity> GetOrCreateAsync(UserContext userContext, TIdentifier identifier, TCreatePayload payload, CancellationToken cancellationToken)
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.GetOrCreateAsync(userContext, identifier, payload, cancellationToken);
    }

    public Task<IReadOnlyCollection<TEntity>> GetOrCreateAsync(
        UserContext userContext,
        IReadOnlyCollection<EnsureExistsRequest<TIdentifier, TCreatePayload>> payloads,
        CancellationToken cancellationToken
    )
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.GetOrCreateAsync(userContext, payloads, cancellationToken);
    }
}
