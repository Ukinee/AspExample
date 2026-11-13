using Ukinee.Ddd.External.Contracts;

namespace Ukinee.Ddd.External.Services;

public class PassingMapService<TEntity> : IMapService<TEntity, TEntity>
{
    public ValueTask<TEntity> Map(TEntity externalEntity, CancellationToken cancellationToken) =>
        ValueTask.FromResult(externalEntity);

    public async ValueTask<IReadOnlyCollection<TEntity>> Map(IReadOnlyCollection<TEntity> externalEntities, CancellationToken cancellationToken) =>
        await ValueTask.FromResult(externalEntities);
}
