using Ukinee.Ddd.Extensions.Versioning.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.Local.Contracts;

public interface ICursorStore<TEntity>
where TEntity : class, IEntityWithVersion<TEntity>
{
   public ValueTask<SyncCursor> GetAsync(CancellationToken cancellationToken);
   public ValueTask SetAsync(SyncCursor cursor, CancellationToken cancellationToken);
   public ValueTask ResetAsync(CancellationToken cancellationToken);
}