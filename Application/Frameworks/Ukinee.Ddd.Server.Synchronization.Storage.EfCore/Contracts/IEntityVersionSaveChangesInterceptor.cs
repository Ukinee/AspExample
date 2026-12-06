using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

public interface IEntityVersionSaveChangesInterceptor<TTag>
{
    public ValueTask Handle(long nextVersion, DbContext context, DbContextEventData eventData, CancellationToken cancellationToken);
}
