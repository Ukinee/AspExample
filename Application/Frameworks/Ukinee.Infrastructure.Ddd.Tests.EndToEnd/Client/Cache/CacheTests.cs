using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Ukinee.Infrastructure.Ddd.Common.LocalCache.Contracts;
using Ukinee.Infrastructure.Ddd.Common.UseCases.Contracts;
using Ukinee.Infrastructure.Ddd.External.Api.UseCaseServicesAdapters;
using Ukinee.Infrastructure.Ddd.External.Contracts;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Borders;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Users;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Extensions;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Cache;

public class CacheTests : ClientTestBase
{
    [Test]
    public async Task Lookup_WhenNeverCached_ReturnsUnknown()
    {
        var cache = GetService<IEntityCache<AnnouncementIdentifier, Announcement>>();
        var id = AnnouncementIdentifier.Create(Guid.NewGuid(), Guid.NewGuid());

        var result = cache.Lookup(id);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsUnknown, Is.True);
            Assert.That(result.Entity, Is.Null);
        }
    }

    [Test]
    public async Task Upsert_ThenLookup_ReturnsHit()
    {
        var cache = GetService<IEntityCache<AnnouncementIdentifier, Announcement>>();
        var entity = CreateEntity();

        cache.Upsert(entity);
        var result = cache.Lookup(entity.Identifier);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsHit, Is.True);
            Assert.That(result.Entity, Is.EqualTo(entity));
        }
    }

    [Test]
    public async Task MarkNotExists_ThenLookup_ReturnsKnownMissing()
    {
        var cache = GetService<IEntityCache<AnnouncementIdentifier, Announcement>>();
        var id = AnnouncementIdentifier.Create(Guid.NewGuid(), Guid.NewGuid());

        cache.MarkNotExists(id);
        var result = cache.Lookup(id);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsKnownMissing, Is.True);
            Assert.That(result.Entity, Is.Null);
        }
    }

    [Test]
    public async Task Invalidate_AfterUpsert_ReturnsUnknown()
    {
        var cache = GetService<IEntityCache<AnnouncementIdentifier, Announcement>>();
        var entity = CreateEntity();

        cache.Upsert(entity);
        cache.Invalidate(entity.Identifier);
        var result = cache.Lookup(entity.Identifier);

        Assert.That(result.IsUnknown, Is.True);
    }

    [Test]
    public async Task Upsert_OverridesKnownMissing()
    {
        var cache = GetService<IEntityCache<AnnouncementIdentifier, Announcement>>();
        var entity = CreateEntity();

        cache.MarkNotExists(entity.Identifier);
        cache.Upsert(entity);
        var result = cache.Lookup(entity.Identifier);

        Assert.That(result.IsHit, Is.True, "Entity now exists; Upsert must beat the negative cache.");
    }

    [Test]
    public async Task MarkNotExists_OverridesUpsert()
    {
        var cache = GetService<IEntityCache<AnnouncementIdentifier, Announcement>>();
        var entity = CreateEntity();

        cache.Upsert(entity);
        cache.MarkNotExists(entity.Identifier);
        var result = cache.Lookup(entity.Identifier);

        Assert.That(result.IsKnownMissing, Is.True, "Fresh knowledge that entity is missing wins over the stale cache entry.");
    }

    [Test]
    public async Task Resync_AfterAnotherClientUpdatesAndDeletes_SyncsBothChangesAndTombstones()
    {
        var actor = ExampleUserFactory.UserAdmin1;
        await EnsureToken(actor);

        // Client A — тот, что под тестом (текущий scope)
        var createUseCase = GetService<ICreateEntityUseCase<Border, CreateBorderRequest>>();
        var cache = GetService<IEntityCache<BorderIdentifier, Border>>();
        var resyncService = GetService<IEntityCacheResyncService<BorderIdentifier, Border>>();

        // Client B — отдельный scope, чтобы его cache invalidation не трогал cache клиента A
        using var scopeB = GetService<IServiceScopeFactory>().CreateScope();
        var createUseCaseB = scopeB.ServiceProvider.GetRequiredService<ExternalGatewayPayloadCreateAdapter<BorderIdentifier, CreateBorderRequest, Border, BorderResponse>>();
        var updateUseCaseB = scopeB.ServiceProvider.GetRequiredService<ExternalGatewayPayloadUpdaterAdapter<BorderIdentifier, UpdateBorderRequest, Border, BorderResponse>>();
        var removeUseCaseB = scopeB.ServiceProvider.GetRequiredService<ExternalGatewayAdapter<BorderIdentifier, Border, BorderResponse>>();

        // --- Наполняем сервер ---
        var a1 = await createUseCase.Execute(actor, ExampleBorderFactory.CreateRequest1, CancellationToken.None);
        var a2 = await createUseCase.Execute(actor, ExampleBorderFactory.CreateRequest2, CancellationToken.None);
        var b1 = await createUseCaseB.CreateAsync(actor, ExampleBorderFactory.CreateRequest3, CancellationToken.None);
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(cache.Lookup(a1.Identifier).IsHit, Is.True, "a1 must be in cache.");
            Assert.That(cache.Lookup(a2.Identifier).IsHit, Is.True, "a2 must be in cache.");
            Assert.That(cache.Lookup(b1.Identifier).IsHit, Is.False, "b1 (created by another client) must not be in cache before initial sync.");
        }

        // --- Client A: первичный sync ---
        await resyncService.Resync(actor, CancellationToken.None);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(cache.Lookup(a1.Identifier).IsHit, Is.True, "a1 must remain in cache after initial sync.");
            Assert.That(cache.Lookup(a2.Identifier).IsHit, Is.True, "a2 must remain in cache after initial sync.");
            Assert.That(cache.Lookup(b1.Identifier).IsHit, Is.True, "b1 (created by another client) must be in cache.");
        }

        var a1StaleContents = cache.Lookup(a1.Identifier).Entity!.Size;
        var a1StaleVersion = cache.Lookup(a1.Identifier).Entity!.GlobalVersion;

        // --- Client B: update a1, delete a2. Cache клиента A не трогается. ---
        var updated = await updateUseCaseB.UpdateAsync(actor, a1.Identifier, ExampleBorderFactory.UpdateRequest1, CancellationToken.None);
        await removeUseCaseB.RemoveAsync(actor, [a2.Identifier], CancellationToken.None);

        // --- Precondition: cache клиента A устарел ---
        using (Assert.EnterMultipleScope())
        {
            Assert.That(
                cache.Lookup(a1.Identifier).Entity!.Size,
                Is.EqualTo(a1StaleContents),
                "Precondition: a1 in cache must be stale before resync."
            );

            Assert.That(
                cache.Lookup(a1.Identifier).Entity!.GlobalVersion,
                Is.EqualTo(a1StaleVersion),
                "Precondition: a1's version must be stale before resync."
            );

            Assert.That(
                cache.Lookup(a2.Identifier).IsHit,
                Is.True,
                "Precondition: a2 must still be present in cache (deleted only on server)."
            );
        }

        // --- Client A: resync ---
        await resyncService.Resync(actor, CancellationToken.None);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(
                cache.Lookup(a1.Identifier).Entity!.Size,
                Is.EqualTo(updated.Size),
                "a1 must reflect the update applied by another client."
            );

            Assert.That(
                cache.Lookup(a1.Identifier).Entity!.GlobalVersion,
                Is.EqualTo(updated.GlobalVersion),
                "a1's version must be bumped to server version."
            );

            Assert.That(
                cache.Lookup(a2.Identifier).IsKnownMissing,
                Is.True,
                "a2 must be evicted from cache via tombstone."
            );

            Assert.That(
                cache.Lookup(b1.Identifier).IsHit,
                Is.True,
                "b1 (unchanged) must remain cached."
            );
        }
    }

    private Announcement CreateEntity()
    {
        return ExampleAnnouncementFactory.Example1;
    }
}
