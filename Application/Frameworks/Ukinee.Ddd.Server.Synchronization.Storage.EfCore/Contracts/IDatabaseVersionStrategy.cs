using Microsoft.EntityFrameworkCore;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

public interface IDatabaseVersionStrategy<TTag>
{
    ValueTask<long> GetNextVersionAsync(DbContext context, CancellationToken cancellationToken);
}