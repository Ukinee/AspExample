using System.Linq.Expressions;
using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Local.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.Local.InMemory.Implementations;

public class VersionedInMemoryReader<TIdentifier, TEntity, TTombstone>(VersionedInMemoryState<TIdentifier, TEntity, TTombstone> state) :
    ILocalRepository<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    public async Task<TEntity?> FindByIdAsync(TIdentifier identifier, Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken)
    {
        var compiledFilter = filter.Compile();

        return state.Read(s => s.FindByIdCore(identifier, compiledFilter));
    }

    public async Task<TEntity?> FindAsync(Specification<TEntity> specification, Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken)
    {
        var compiledFilter = filter.Compile();

        return state.Read(s =>
            {
                var filtered = s.Enumerate(s.Entities, compiledFilter);

                return specification.Evaluate(filtered).FirstOrDefault();
            }
        );
    }

    public IAsyncEnumerable<TEntity> FindManyAsync(Specification<TEntity> specification, Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken)
    {
        var compiledFilter = filter.Compile();

        return state
            .Read(s =>
                {
                    var filtered = s.Enumerate(s.Entities, compiledFilter);

                    return specification.Evaluate(filtered).ToList();
                }
            )
            .ToAsyncEnumerable();
    }

    public IAsyncEnumerable<TEntity> FindManyByIdAsync(IEnumerable<TIdentifier> identifiers, Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken)
    {
        var compiledFilter = filter.Compile();

        return state
            .Read(ReadFiltered)
            .ToList()
            .ToAsyncEnumerable();

        IEnumerable<TEntity> ReadFiltered(VersionedInMemoryState<TIdentifier, TEntity, TTombstone>.Snapshot s)
        {
            // ReSharper disable once PossibleMultipleEnumeration
            foreach (var identifier in identifiers)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (s.Entities.TryGetValue(identifier, out var entity) && compiledFilter.Invoke(entity))
                {
                    yield return entity;
                }
            }
        }
    }
}
