using Microsoft.EntityFrameworkCore;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;

public interface IVersionStrategy<TTag>
{
    ValueTask<long> GetNextVersionAsync(DbContext context, CancellationToken cancellationToken);
}