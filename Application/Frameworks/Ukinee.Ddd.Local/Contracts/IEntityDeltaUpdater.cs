using Ukinee.Ddd.Common.Entities;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.UseCaseServices.Contracts;

public interface IEntityDeltaUpdater<in TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
{
    public Task<TEntity> Update(UserContext userContext, TIdentifier identifier,  Func<TEntity, TEntity> updateFactory, CancellationToken cancellationToken);
}
