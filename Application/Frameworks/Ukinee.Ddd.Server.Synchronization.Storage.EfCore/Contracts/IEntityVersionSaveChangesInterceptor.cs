using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

public interface IEntityVersionSaveChangesInterceptor<TTag>
{
    public ValueTask Handle(long nextVersion, DbContext context, CursorCounter cursorCounter, CancellationToken cancellationToken);
}
