using Microsoft.EntityFrameworkCore;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;

public interface IDatabaseVersionStrategy<TTag>
{
    ValueTask<long> GetNextVersionAsync(DbContext context, CancellationToken cancellationToken);
}