using Ukinee.Ddd.Common.Entities;
using Ukinee.Users;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.UseCases.Contracts;

public interface IEnsureExistsEntityUseCase<TIdentifier, TEntity, TPayload>
where TEntity : IEntity<TIdentifier>
where TIdentifier : struct
{
    public Task<TEntity> Execute(UserContext userContext, TIdentifier identifier, TPayload payload, CancellationToken cancellationToken);
    public Task<IReadOnlyCollection<TEntity>> Execute(UserContext userContext, IReadOnlyCollection<EnsureExistsRequest<TIdentifier, TPayload>> payloads, CancellationToken cancellationToken);
}
