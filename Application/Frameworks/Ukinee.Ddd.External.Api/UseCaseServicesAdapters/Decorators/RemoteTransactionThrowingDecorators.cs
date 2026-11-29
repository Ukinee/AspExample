using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Ddd.Common.UseCaseServices.Decorators;
using Ukinee.Ddd.External.Contracts;

namespace Ukinee.Ddd.External.Api.UseCaseServicesAdapters.Decorators;

public class RemoteTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>(
    IUnitOfWorkProvider uowProvider,
    IRemoteEntityCreator<TEntity, TCreatePayload> inner
) : TransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>(uowProvider, inner),
    IRemoteEntityCreator<TEntity, TCreatePayload>
where TEntity : class, IEntity;

public class RemoteTransactionThrowingPayloadUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>(
    IUnitOfWorkProvider uowProvider,
    IRemoteEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload> inner
) : TransactionThrowingUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>(uowProvider, inner),
    IRemoteEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : notnull;

public class RemoteTransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>(
    IUnitOfWorkProvider uowProvider,
    IRemoteEntityRemover<TIdentifier, TEntity> inner
) : TransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>(uowProvider, inner),
    IRemoteEntityRemover<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : notnull;

public class RemoteTransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>(
    IUnitOfWorkProvider uowProvider,
    IRemoteEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload> inner
) : TransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>(uowProvider, inner),
    IRemoteEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : notnull;
