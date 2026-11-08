using Microsoft.EntityFrameworkCore;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;

public interface IVersionStrategy<TTag>
{
    ValueTask<long> GetNextVersionAsync(DbContext context, CancellationToken cancellationToken);
}