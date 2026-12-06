using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.UseCases;

public class EnsureExistsEntityUseCase<TIdentifier, TEntity, TPayload>(IEntityEnsureExistsCreator<TIdentifier, TEntity, TPayload> entityEnsureExistsCreator)
    : IEnsureExistsEntityUseCase<TIdentifier, TEntity, TPayload>
where TIdentifier : struct
where TEntity : IEntity<TIdentifier>
{
    public async Task<TEntity> Execute(
        UserContext userContext,
        TIdentifier identifier,
        TPayload payload,
        CancellationToken cancellationToken
    )
    {
        return await entityEnsureExistsCreator.GetOrCreateAsync(userContext, identifier, payload, cancellationToken);
    }

    public async Task<IReadOnlyCollection<TEntity>> Execute(
        UserContext userContext,
        IReadOnlyCollection<EnsureExistsRequest<TIdentifier, TPayload>> payloads,
        CancellationToken cancellationToken
    )
    {
        return await entityEnsureExistsCreator.GetOrCreateAsync(userContext, payloads, cancellationToken);
    }
}

public class TransactionEnsureExistsEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TPayload>(
    IEnsureExistsEntityUseCase<TIdentifier, TEntity, TPayload> inner,
    IUnitOfWorkFactory unitOfWorkFactory
) : IEnsureExistsEntityUseCase<TIdentifier, TEntity, TPayload>
where TIdentifier : struct
where TEntity : IEntity<TIdentifier>
{
    public async Task<TEntity> Execute(UserContext userContext, TIdentifier identifier, TPayload payload, CancellationToken cancellationToken)
    {
        await using var uow = unitOfWorkFactory.Create<TTag>();

        var result = await inner.Execute(userContext, identifier, payload, cancellationToken);

        await uow.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<IReadOnlyCollection<TEntity>> Execute(
        UserContext userContext,
        IReadOnlyCollection<EnsureExistsRequest<TIdentifier, TPayload>> payloads,
        CancellationToken cancellationToken
    )
    {
        await using var uow = unitOfWorkFactory.Create<TTag>();

        var result = await inner.Execute(userContext, payloads, cancellationToken);

        await uow.CommitAsync(cancellationToken);

        return result;
    }
}
