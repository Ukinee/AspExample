using System.Linq.Expressions;
using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;

namespace Ukinee.Ddd.Common.Storage.Contracts;

public interface ILocalRepository<in TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public Task<TEntity?> FindByIdAsync(TIdentifier identifier, Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken);
    public Task<TEntity?> FindAsync(Specification<TEntity> specification, Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken);
    public IAsyncEnumerable<TEntity> FindManyAsync(Specification<TEntity> specification, Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken);
    public IAsyncEnumerable<TEntity> FindManyByIdAsync(IEnumerable<TIdentifier> identifiers, Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken);
}

public interface IEditableLocalRepository<TIdentifier, TEntity> : ILocalRepository<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public Task AddRange(
        IReadOnlyCollection<TEntity> entities,
        CancellationToken cancellationToken
    );

    Task<UpdateResult<TEntity>> UpdateByIdAsync(
        TIdentifier identifier,
        Expression<Func<TEntity, bool>> filter,
        Func<TEntity, TEntity> update,
        CancellationToken cancellationToken
    );

    Task<IReadOnlyList<UpdateResult<TEntity>>> UpdateManyByIdAsync(
        IReadOnlyCollection<TIdentifier> identifiers,
        Expression<Func<TEntity, bool>> filter,
        Func<TIdentifier, TEntity, TEntity> update,
        CancellationToken cancellationToken
    );

    public Task<IReadOnlyCollection<TEntity>> RemoveRange(
        IReadOnlyCollection<TIdentifier> identifiers,
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken
    );
}
