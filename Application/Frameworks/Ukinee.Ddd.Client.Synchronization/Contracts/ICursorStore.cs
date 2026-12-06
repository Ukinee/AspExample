using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.Contracts;

public interface ICursorStore<TEntity>
where TEntity : class, IEntityWithVersion<TEntity>
{
   public ValueTask<SyncCursor> GetAsync(CancellationToken cancellationToken);
   public ValueTask SetAsync(SyncCursor cursor, CancellationToken cancellationToken);
   public ValueTask ResetAsync(CancellationToken cancellationToken);
}