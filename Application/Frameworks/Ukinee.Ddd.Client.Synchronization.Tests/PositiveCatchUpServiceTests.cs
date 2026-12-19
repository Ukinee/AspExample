using AspExample.Examples;
using AspExample.Examples.Setups;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Client.Synchronization.Tests.Mocks;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.Utils.Extensions;
using Ukinee.Dsl.Core;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Users;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Extensions;

namespace Ukinee.Ddd.Client.Synchronization.Tests;

public class PositiveCatchUpServiceTests : ClientTestBase
{
    protected override void Configure(IServiceCollection services)
    {
        services.RegisterSynchronizationExampleLeaf<ExampleServerHub>(new RegistrationContext(), Configuration, Config);
    }

    [Test]
    public async Task Invariant_Create_DoesNotUpdateStorage()
    {
        var createUseCase = GetService<ICreateEntityUseCase<Announcement, CreateAnnouncementRequest>>();
        var getUseCase = GetService<IGetEntityUseCase<AnnouncementIdentifier, Announcement>>();

        var payload = ExampleAnnouncementFactory.CreateRequest1;
        var executor = ExampleUserFactory.User1;

        var createdResult = await createUseCase.Execute(executor, payload, CancellationToken.None);
        var getResult = getUseCase.Execute(executor, createdResult.Identifier, CancellationToken.None);

        Assert.ThrowsAsync<EntityNotFoundException<AnnouncementIdentifier, Announcement>>(() => getResult);
    }

    [Test]
    public async Task Create_ThanCatchUp_ShouldReturnSingleEntity()
    {
        var createUseCase = GetService<ICreateEntityUseCase<Announcement, CreateAnnouncementRequest>>();
        var resyncService = GetService<IEntityResyncService<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>>();
        var remoteReader = GetService<ITransportEntityReader<AnnouncementIdentifier, Announcement>>();

        var payload = ExampleAnnouncementFactory.CreateRequest1;
        var executor = ExampleUserFactory.User1;
        var syncTarget = new TestingSyncTarget<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>();

        var createdResult = await createUseCase.Execute(executor, payload, CancellationToken.None);
        var versionedResult = await remoteReader.GetByIdAsync(executor, createdResult.Identifier, CancellationToken.None);

        var cursor = SyncCursor.InitNotSeen(versionedResult.GlobalVersion);
        syncTarget.SyncCursor = cursor;

        await resyncService.CatchUp(executor, syncTarget, CancellationToken.None);

        Assert.That(syncTarget.SyncDatas, Has.Count.EqualTo(1));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(syncTarget.SyncDatas[0].Upsert, Has.Count.EqualTo(1));
            Assert.That(syncTarget.SyncDatas[0].Tombstones, Is.Empty);
            Assert.That(syncTarget.SyncDatas[0].Upsert.Single(), Is.EqualTo(createdResult));
        }
    }

    [Test]
    public async Task Update_ThanCatchUp_ShouldReturnSingleEntity()
    {
        var createUseCase = GetService<ICreateEntityUseCase<Announcement, CreateAnnouncementRequest>>();
        var updateUseCase = GetService<IUpdateEntityUseCase<AnnouncementIdentifier, Announcement, UpdateAnnouncementContentsRequest>>();
        var resyncService = GetService<IEntityResyncService<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>>();
        var remoteReader = GetService<ITransportEntityReader<AnnouncementIdentifier, Announcement>>();

        var createPayload = ExampleAnnouncementFactory.CreateRequest1;
        var updatePayload = ExampleAnnouncementFactory.UpdateRequest1;
        var executor = ExampleUserFactory.User1;
        var syncTarget = new TestingSyncTarget<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>();

        var createdResult = await createUseCase.Execute(executor, createPayload, CancellationToken.None);
        var versionedResult = await remoteReader.GetByIdAsync(executor, createdResult.Identifier, CancellationToken.None);

        var updatedResult = await updateUseCase.Execute(executor, createdResult.Identifier, updatePayload, CancellationToken.None);

        var cursor = SyncCursor.InitSeen(versionedResult.GlobalVersion);
        syncTarget.SyncCursor = cursor;

        await resyncService.CatchUp(executor, syncTarget, CancellationToken.None);

        Assert.That(syncTarget.SyncDatas, Has.Count.EqualTo(1));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(syncTarget.SyncDatas[0].Upsert, Has.Count.EqualTo(1));
            Assert.That(syncTarget.SyncDatas[0].Tombstones, Is.Empty);
            Assert.That(syncTarget.SyncDatas[0].Upsert.Single(), Is.EqualTo(updatedResult));
        }
    }

    [Test]
    public async Task Delete_ThanCatchUp_ShouldReturnSingleTombstone()
    {
        var createUseCase = GetService<ICreateEntityUseCase<Announcement, CreateAnnouncementRequest>>();
        var deleteUseCase = GetService<IRemoveEntityUseCase<AnnouncementIdentifier, Announcement>>();
        var resyncService = GetService<IEntityResyncService<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>>();
        var remoteReader = GetService<ITransportEntityReader<AnnouncementIdentifier, Announcement>>();

        var createPayload = ExampleAnnouncementFactory.CreateRequest1;
        var executor = ExampleUserFactory.User1;
        var syncTarget = new TestingSyncTarget<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>();

        var createdResult = await createUseCase.Execute(executor, createPayload, CancellationToken.None);
        var versionedResult = await remoteReader.GetByIdAsync(executor, createdResult.Identifier, CancellationToken.None);

        await deleteUseCase.Execute(executor, createdResult.Identifier, CancellationToken.None);

        var cursor = SyncCursor.InitSeen(versionedResult.GlobalVersion);
        syncTarget.SyncCursor = cursor;

        await resyncService.CatchUp(executor, syncTarget, CancellationToken.None);

        Assert.That(syncTarget.SyncDatas, Has.Count.EqualTo(1));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(syncTarget.SyncDatas[0].Tombstones, Has.Count.EqualTo(1));
            Assert.That(syncTarget.SyncDatas[0].Upsert, Is.Empty);
        }
    }

    [Test]
    public async Task CreateAndUpdate_ThanCatchUp_ShouldReturnSingleEntity()
    {
        var createUseCase = GetService<ICreateEntityUseCase<Announcement, CreateAnnouncementRequest>>();
        var updateUseCase = GetService<IUpdateEntityUseCase<AnnouncementIdentifier, Announcement, UpdateAnnouncementContentsRequest>>();
        var resyncService = GetService<IEntityResyncService<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>>();
        var remoteReader = GetService<ITransportEntityReader<AnnouncementIdentifier, Announcement>>();

        var createPayload = ExampleAnnouncementFactory.CreateRequest1;
        var updatePayload = ExampleAnnouncementFactory.UpdateRequest1;
        var executor = ExampleUserFactory.User1;
        var syncTarget = new TestingSyncTarget<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>();

        var createdResult = await createUseCase.Execute(executor, createPayload, CancellationToken.None);
        var versionedResult = await remoteReader.GetByIdAsync(executor, createdResult.Identifier, CancellationToken.None);
        
        var updatedResult = await updateUseCase.Execute(executor, createdResult.Identifier, updatePayload, CancellationToken.None);

        var cursor = SyncCursor.InitNotSeen(versionedResult.GlobalVersion);
        syncTarget.SyncCursor = cursor;

        await resyncService.CatchUp(executor, syncTarget, CancellationToken.None);

        Assert.That(syncTarget.SyncDatas, Has.Count.EqualTo(1));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(syncTarget.SyncDatas[0].Upsert, Has.Count.EqualTo(1));
            Assert.That(syncTarget.SyncDatas[0].Tombstones, Is.Empty);

            var announcement = syncTarget.SyncDatas[0].Upsert.Single();

            Assert.That(announcement.Contents, Is.EqualTo(updatedResult.Contents));
        }
    }

    [Test]
    public async Task CreateAndDelete_ThanCatchUp_ShouldReturnSingleTombstone()
    {
        var createUseCase = GetService<ICreateEntityUseCase<Announcement, CreateAnnouncementRequest>>();
        var deleteUseCase = GetService<IRemoveEntityUseCase<AnnouncementIdentifier, Announcement>>();
        var resyncService = GetService<IEntityResyncService<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>>();
        var remoteReader = GetService<ITransportEntityReader<AnnouncementIdentifier, Announcement>>();

        var createPayload = ExampleAnnouncementFactory.CreateRequest1;
        var executor = ExampleUserFactory.User1;
        var syncTarget = new TestingSyncTarget<AnnouncementIdentifier, Announcement, SimpleTombstone<AnnouncementIdentifier, Announcement>>();

        var createdResult = await createUseCase.Execute(executor, createPayload, CancellationToken.None);
        var versionedResult = await remoteReader.GetByIdAsync(executor, createdResult.Identifier, CancellationToken.None);

        await deleteUseCase.Execute(executor, createdResult.Identifier, CancellationToken.None);

        var cursor = SyncCursor.InitNotSeen(versionedResult.GlobalVersion);
        syncTarget.SyncCursor = cursor;

        await resyncService.CatchUp(executor, syncTarget, CancellationToken.None);

        Assert.That(syncTarget.SyncDatas, Has.Count.EqualTo(1));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(syncTarget.SyncDatas[0].Tombstones, Has.Count.EqualTo(1));
            Assert.That(syncTarget.SyncDatas[0].Upsert, Is.Empty);
        }
    }
}
