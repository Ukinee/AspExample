using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

public class CursorCounter
{
    private readonly Dictionary<Type, int> _cursors = new Dictionary<Type, int>();

    public ref int Get<TEntity>()
    {
        return ref CollectionsMarshal.GetValueRefOrAddDefault(_cursors, typeof(TEntity), out _);
    }
}

public class SaveChangesVersionInterceptor<TTag>(
    IEnumerable<IEntityVersionSaveChangesInterceptor<TTag>> interceptors,
    IDatabaseVersionStrategy<TTag> databaseVersionStrategy
) : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default
    )
    {
        var context = eventData.Context;

        if (context == null)
            return await base.SavingChangesAsync(eventData, result, cancellationToken);

        var hasChangedVersionedEntities = context
            .ChangeTracker
            .Entries()
            .Any(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted && e.Entity is IEntityWithVersion);

        if (hasChangedVersionedEntities == false)
            return await base.SavingChangesAsync(eventData, result, cancellationToken);

        var cursorCounter = new CursorCounter();

        var nextVersion = await databaseVersionStrategy.GetNextVersionAsync(context, cancellationToken);

        foreach (var interceptor in interceptors)
            await interceptor.Handle(nextVersion, context, cursorCounter, cancellationToken);

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
