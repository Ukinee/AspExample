using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using NUnit.Framework;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.InMemory.Dsl;
using Ukinee.Ddd.Common.Transport.HttpClient.Dsl;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Ddd.Common.UnitOfWork.Startup;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Common.Utils.TestBases;
using Ukinee.Infrastructure.Ddd.Tests.Domain;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Borders;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Tests.Integration.Transactions;

public class UnsupportedTransactionServicesThrowsTests : TestBase
{
    protected override void ConfigureServices(IServiceCollection services)
    {
        var mediatrOptions = new MediatRConfig {
            AssembliesToScanHandlers = [typeof(Program).Assembly]
        };

        var registrationPolicy = new RegistrationPolicy();

        services
            .SetupUnitOfWork()
            .SetupCommonServices(mediatrOptions);

        services
            .RegisterModule<TestingTag>()
            .ApiDatasource.Register(httpClientBuilder =>
                {
                    httpClientBuilder
                        .ConfigureHttpClient(client =>
                            {
                                client.Timeout = TimeSpan.FromMinutes(3);
                                client.BaseAddress = new Uri("options.BaseServerAddress");
                            }
                        )
                        .AddDefaultLogger()
                        .SetHandlerLifetime(TimeSpan.FromMinutes(3));
                }
            )
            .Entity<AnnouncementIdentifier, Announcement>(entityConfigurator => entityConfigurator
                .InMemoryStoreContext(contextConfigurator => contextConfigurator
                    .Ddd.Register(dddConfigurator => dddConfigurator
                        .AllowAllAccess()
                        .AddCreateFeature<CreateAnnouncementRequest, CreateAnnouncementRequestValidator, AnnouncementFactory>()
                        .AddUpdateFeature<UpdateAnnouncementContentsRequest, UpdateAnnouncementContentsRequestValidator, AnnouncementFactory>()
                    )
                )
            )
            .Entity<BorderIdentifier, Border>(entityConfigurator => entityConfigurator
                .ApiTransportContext(contextConfigurator => contextConfigurator
                    .Ddd.Register<BorderResponse>(dddConfigurator => dddConfigurator
                        .WithMapper<BorderMapService>()
                        .AddCreateFeature<CreateBorderRequest>()
                        .AddUpdateFeature<UpdateBorderRequest>()
                    )
                )
            )
            .Build(registrationPolicy);
    }

    private static CancellationToken CancellationToken => CancellationToken.None;
    private static UserContext UserContext => UserContext.Test;

    [Test]
    public async Task CreateUseCase_InMemory_ShouldFail_TransactionNotSupported()
    {
        var useCase = GetService<ICreateEntityUseCase<Announcement, CreateAnnouncementRequest>>();

        Assert.ThrowsAsync<NotSupportedException>(async () => await ExecuteInTransactionContext(async () => await useCase.Execute(
                    UserContext,
                    ExampleAnnouncementFactory.CreateRequest1,
                    CancellationToken
                )
            )
        );
    }

    [Test]
    public async Task CreateUseCase_Api_ShouldFail_TransactionNotSupported()
    {
        var useCase = GetService<ICreateEntityUseCase<Border, CreateBorderRequest>>();

        Assert.ThrowsAsync<NotSupportedException>(async () => await ExecuteInTransactionContext(async () => await useCase.Execute(
                    UserContext,
                    ExampleBorderFactory.CreateRequest1,
                    CancellationToken
                )
            )
        );
    }

    [Test]
    public async Task UpdateUseCase_InMemory_ShouldFail_TransactionNotSupported()
    {
        var useCase = GetService<IUpdateEntityUseCase<AnnouncementIdentifier, Announcement, UpdateAnnouncementContentsRequest>>();

        Assert.ThrowsAsync<NotSupportedException>(async () => await ExecuteInTransactionContext(async () => await useCase.Execute(
                    UserContext,
                    ExampleAnnouncementFactory.Example1.Identifier,
                    ExampleAnnouncementFactory.UpdateRequest1,
                    CancellationToken
                )
            )
        );
    }

    [Test]
    public async Task UpdateUseCase_Api_ShouldFail_TransactionNotSupported()
    {
        var useCase = GetService<IUpdateEntityUseCase<BorderIdentifier, Border, UpdateBorderRequest>>();

        Assert.ThrowsAsync<NotSupportedException>(async () => await ExecuteInTransactionContext(async () => await useCase.Execute(
                    UserContext,
                    ExampleBorderFactory.Example1.Identifier,
                    ExampleBorderFactory.UpdateRequest1,
                    CancellationToken
                )
            )
        );
    }

    [Test]
    public async Task DeleteUseCase_InMemory_ShouldFail_TransactionNotSupported()
    {
        var useCase = GetService<IRemoveEntityUseCase<AnnouncementIdentifier, Announcement>>();

        Assert.ThrowsAsync<NotSupportedException>(async () => await ExecuteInTransactionContext(async () => await useCase.Execute(
                    UserContext,
                    ExampleAnnouncementFactory.Example1.Identifier,
                    CancellationToken
                )
            )
        );
    }

    [Test]
    public async Task DeleteUseCase_Api_ShouldFail_TransactionNotSupported()
    {
        var useCase = GetService<IRemoveEntityUseCase<BorderIdentifier, Border>>();

        Assert.ThrowsAsync<NotSupportedException>(async () => await ExecuteInTransactionContext(async () => await useCase.Execute(
                    UserContext,
                    ExampleBorderFactory.Example1.Identifier,
                    CancellationToken
                )
            )
        );
    }

    [Test]
    public async Task DeltaUpdateUseCase_InMemory_ShouldFail_TransactionNotSupported()
    {
        var useCase = GetService<ILocalDeltaUpdateEntityUseCase<AnnouncementIdentifier, Announcement>>();

        Assert.ThrowsAsync<NotSupportedException>(async () => await ExecuteInTransactionContext(async () => await useCase.Execute(
                    UserContext,
                    ExampleAnnouncementFactory.Example1.Identifier,
                    (old) => old,
                    CancellationToken
                )
            )
        );
    }

    private async Task ExecuteInTransactionContext(AsyncTestDelegate action)
    {
        var uowFactory = GetService<IUnitOfWorkFactory>();

        await using var uow = uowFactory.Create<TestingTag>();

        await action.Invoke();

        await uow.RollbackAsync(CancellationToken.None);
    }
}
