using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using NUnit.Framework;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.InMemory.Dsl;
using Ukinee.Ddd.Common.UnitOfWork.Startup;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.DependenciesStartup;
using Ukinee.Infrastructure.Ddd.Tests.Common.Utils.TestBases;
using Ukinee.Infrastructure.Ddd.Tests.Domain;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Borders;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Cookies;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Users;

namespace Ukinee.Infrastructure.Ddd.Tests.Integration.CrudOperations;

public class CrudCreationServiceTests : TestBase
{
    private CancellationToken CancellationToken => CancellationToken.None;

    protected override void ConfigureServices(IServiceCollection services)
    {
        var mediatrOptions = new MediatRConfig {
            AssembliesToScanHandlers = [typeof(Program).Assembly]
        };

        var registrationPolicy = new RegistrationPolicy();

        services
            .AddLogging()
            .SetupUnitOfWork()
            .SetupMediatR(mediatrOptions)
            .SetupJson();

        services
            .RegisterModule<TestingTag>()
            .Entity<AnnouncementIdentifier, Announcement>(contextConfigurator => contextConfigurator
                .InMemoryStoreContext(storeContext => storeContext
                    .Ddd.Register(dddConfigurator => dddConfigurator
                        .AllowAllAccess()
                        .AddCreateFeature<CreateAnnouncementRequest, CreateAnnouncementRequestValidator, AnnouncementFactory>()
                        .AddUpdateFeature<UpdateAnnouncementContentsRequest, UpdateAnnouncementContentsRequestValidator, AnnouncementFactory>()
                    )
                )
            )
            .Entity<BorderIdentifier, Border>(contextConfigurator => contextConfigurator
                .InMemoryStoreContext(storeContext => storeContext
                    .Ddd.Register(dddConfigurator => dddConfigurator
                        .AllowAllAccess()
                        .AddCreateFeature<CreateBorderRequest, CreateBorderRequestValidator, BorderFactory>()
                        .AddUpdateFeature<UpdateBorderRequest, UpdateBorderRequestValidator, BorderFactory>()
                    )
                )
            )
            .Entity<CookieIdentifier, Cookie>(contextConfigurator => contextConfigurator
                .InMemoryStoreContext(storeContext => storeContext
                    .Ddd.Register(dddConfigurator => dddConfigurator
                        .AllowAllAccess()
                        .AddCreateFeature<CreateCookieRequest, CreateCookieRequestValidator, CookieFactory>()
                        .AddUpdateFeature<UpdateCookieRequest, UpdateCookieRequestValidator, CookieFactory>()
                    )
                )
            )
            .Build(registrationPolicy);
    }

#region Create
    [Test]
    public async Task CreateUseCase_CreatesEntity()
    {
        var getUseCase = GetService<IGetEntityUseCase<AnnouncementIdentifier, Announcement>>();
        var createUseCase = GetService<ICreateEntityUseCase<Announcement, CreateAnnouncementRequest>>();
        var request = ExampleAnnouncementFactory.CreateRequest1;

        var actor1 = ExampleUserFactory.User1;

        var creationResult1 = await createUseCase.Execute(actor1, request, CancellationToken);
        var foundResult11 = await getUseCase.Execute(actor1, creationResult1.Identifier, CancellationToken);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(foundResult11, Is.SameAs(creationResult1));
        }
    }
#endregion

#region Update
    [Test]
    public async Task UpdateUseCase_EditsEntity()
    {
        var updateUseCase = GetService<IUpdateEntityUseCase<AnnouncementIdentifier, Announcement, UpdateAnnouncementContentsRequest>>();

        Seed<AnnouncementIdentifier, Announcement>(ExampleAnnouncementFactory.Example1, ExampleAnnouncementFactory.Example2, ExampleAnnouncementFactory.Example3);

        var actor1 = ExampleUserFactory.User1;

        var identifier = ExampleAnnouncementFactory.Example2.Identifier;
        var request = ExampleAnnouncementFactory.UpdateRequest1;

        var resultActor1 = await updateUseCase.Execute(actor1, identifier, request, CancellationToken);

        Assert.That(resultActor1.Contents, Is.EqualTo(request.Contents));
    }
#endregion

#region Delete
    [Test]
    public async Task DeleteUseCase_DeletesEntity()
    {
        var useCase = GetService<IRemoveEntityUseCase<AnnouncementIdentifier, Announcement>>();

        Seed<AnnouncementIdentifier, Announcement>(ExampleAnnouncementFactory.Example1, ExampleAnnouncementFactory.Example2, ExampleAnnouncementFactory.Example3);

        var actor1 = ExampleUserFactory.User1;

        var identifier = ExampleAnnouncementFactory.Example1.Identifier;

        await useCase.Execute(actor1, identifier, CancellationToken);
        var actor1Task = useCase.Execute(actor1, identifier, CancellationToken);

        Assert.ThrowsAsync<EntityNotFoundException<AnnouncementIdentifier, Announcement>>(() => actor1Task);
    }

#endregion

    private void Seed<TIdentifier, TEntity>(params TEntity[] entities)
    where TEntity : IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        var repository = GetService<IEditableLocalRepository<TIdentifier, TEntity>>();
        repository.AddRange(entities, CancellationToken);
    }
}
