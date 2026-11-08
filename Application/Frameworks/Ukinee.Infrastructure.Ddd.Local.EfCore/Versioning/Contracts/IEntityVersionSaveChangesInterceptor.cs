using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;

public interface IEntityVersionSaveChangesInterceptor<TTag>
{
    public ValueTask Handle(long nextVersion, DbContext context, DbContextEventData eventData, CancellationToken cancellationToken);
}
