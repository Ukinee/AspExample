using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Ukinee.Ddd.Common.Transport.Contracts;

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
