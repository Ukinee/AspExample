using System;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Ddd.Common.UseCaseServices.Decorators;

namespace Ukinee.Ddd.Common.Transport.HttpClient.UseCaseServicesAdapters.Decorators;

public class TransportTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>(
    IUnitOfWorkProvider uowProvider,
    ITransportEntityCreator<TEntity, TCreatePayload> inner
) : TransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>(uowProvider, inner),
    ITransportEntityCreator<TEntity, TCreatePayload>
where TEntity : class, IEntity;

public class TransportTransactionThrowingPayloadUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>(
    IUnitOfWorkProvider uowProvider,
    ITransportEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload> inner
) : TransactionThrowingUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>(uowProvider, inner),
    ITransportEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;

public class TransportTransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>(
    IUnitOfWorkProvider uowProvider,
    ITransportEntityRemover<TIdentifier, TEntity> inner
) : TransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>(uowProvider, inner),
    ITransportEntityRemover<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;

public class TransportTransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>(
    IUnitOfWorkProvider uowProvider,
    ITransportEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload> inner
) : TransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>(uowProvider, inner),
    ITransportEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;
