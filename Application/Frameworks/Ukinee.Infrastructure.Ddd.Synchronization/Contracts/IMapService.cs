using System.Runtime.CompilerServices;

namespace Ukinee.Infrastructure.Ddd.Synchronization.Contracts;

public interface IMapService<in TResponse, TEntity>
{
    public ValueTask<TEntity> Map(TResponse externalEntity, CancellationToken cancellationToken);
    public ValueTask<IReadOnlyCollection<TEntity>> Map(IReadOnlyCollection<TResponse> externalEntities, CancellationToken cancellationToken);

    public async IAsyncEnumerable<TEntity> Map(IAsyncEnumerable<TResponse> externalEntities, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var element in externalEntities.WithCancellation(cancellationToken))
            yield return await Map(element, cancellationToken);
    }
}
