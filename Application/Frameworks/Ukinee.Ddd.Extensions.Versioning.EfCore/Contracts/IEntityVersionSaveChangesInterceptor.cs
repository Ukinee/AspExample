using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;

public interface IEntityVersionSaveChangesInterceptor<TTag>
{
    public ValueTask Handle(long nextVersion, DbContext context, DbContextEventData eventData, CancellationToken cancellationToken);
}
