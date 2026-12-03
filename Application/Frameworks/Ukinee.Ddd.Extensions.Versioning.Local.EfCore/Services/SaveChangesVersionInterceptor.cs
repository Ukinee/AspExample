using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Services;

public class SaveChangesVersionInterceptor<TTag>(IEnumerable<IEntityVersionSaveChangesInterceptor<TTag>> interceptors, IDatabaseVersionStrategy<TTag> databaseVersionStrategy)
    : SaveChangesInterceptor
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

        var nextVersion = await databaseVersionStrategy.GetNextVersionAsync(context, cancellationToken);

        foreach (var interceptor in interceptors)
            await interceptor.Handle(nextVersion, context, eventData, cancellationToken);

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}