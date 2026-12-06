using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.UseCases;

public class LocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>(ILocalEntityDeltaUpdater<TIdentifier, TEntity> updater) : ILocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public async Task<TEntity> Execute(UserContext userContext, TIdentifier identifier, Func<TEntity, TEntity> updateFactory, CancellationToken cancellationToken)
    {
        return await updater.Update(userContext, identifier, updateFactory, cancellationToken);
    }
}

public class TransactionLocalDeltaUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity>(
    IUnitOfWorkFactory unitOfWorkFactory,
    ILocalDeltaUpdateEntityUseCase<TIdentifier, TEntity> inner
) : ILocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public async Task<TEntity> Execute(UserContext userContext, TIdentifier identifier, Func<TEntity, TEntity> updateFactory, CancellationToken cancellationToken)
    {
        await using var uow = unitOfWorkFactory.Create<TTag>();

        var result = await inner.Execute(userContext, identifier, updateFactory, cancellationToken);

        await uow.CommitAsync(cancellationToken);

        return result;
    }
}
