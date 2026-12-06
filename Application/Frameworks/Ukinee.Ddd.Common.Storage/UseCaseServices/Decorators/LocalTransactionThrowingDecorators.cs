using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Ddd.Common.UseCaseServices.Decorators;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.UseCaseServices.Decorators;

public class TransactionThrowingEntityDeltaUpdaterDecorator<TIdentifier, TEntity>(
    IUnitOfWorkProvider uowProvider,
    ILocalEntityDeltaUpdater<TIdentifier, TEntity> inner
) : ILocalEntityDeltaUpdater<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
{
    public Task<TEntity> Update(UserContext userContext, TIdentifier identifier, Func<TEntity, TEntity> updateFactory, CancellationToken cancellationToken)
    {
        if (uowProvider.Current != null)
            throw new NotSupportedException($"Transactions not supported for {typeof(TEntity).Name}");

        return inner.Update(userContext, identifier, updateFactory, cancellationToken);
    }
}

public class LocalTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>(
    IUnitOfWorkProvider uowProvider,
    ILocalEntityCreator<TEntity, TCreatePayload> inner
) : TransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>(uowProvider, inner),
    ILocalEntityCreator<TEntity, TCreatePayload>
where TEntity : class, IEntity;

public class LocalTransactionThrowingPayloadUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>(
    IUnitOfWorkProvider uowProvider,
    ILocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload> inner
) : TransactionThrowingUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>(uowProvider, inner),
    ILocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;

public class LocalTransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>(
    IUnitOfWorkProvider uowProvider,
    ILocalEntityRemover<TIdentifier, TEntity> inner
) : TransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>(uowProvider, inner),
    ILocalEntityRemover<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;

public class LocalTransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>(
    IUnitOfWorkProvider uowProvider,
    ILocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload> inner
) : TransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>(uowProvider, inner),
    ILocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;
