using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ukinee.Ddd.Common.Transport.Contracts;

namespace Ukinee.Ddd.Common.Transport.Services;

public class PassingMapService<TEntity> : IMapService<TEntity, TEntity>
{
    public ValueTask<TEntity> Map(TEntity externalEntity, CancellationToken cancellationToken) =>
        ValueTask.FromResult(externalEntity);

    public async ValueTask<IReadOnlyCollection<TEntity>> Map(IReadOnlyCollection<TEntity> externalEntities, CancellationToken cancellationToken) =>
        await ValueTask.FromResult(externalEntities);
}
