using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ukinee.Ddd.Common.Transport.Contracts;

namespace Ukinee.Ddd.Common.Transport.Services;

public class FuncMapService<TSource, TEntity>(Func<TSource, TEntity> factory) : IMapService<TSource, TEntity>
{
    public ValueTask<TEntity> Map(TSource externalEntity, CancellationToken cancellationToken) =>
        ValueTask.FromResult(factory.Invoke(externalEntity));

    public async ValueTask<IReadOnlyCollection<TEntity>> Map(IReadOnlyCollection<TSource> externalEntities, CancellationToken cancellationToken) =>
        externalEntities.Select(factory.Invoke).ToList();
}