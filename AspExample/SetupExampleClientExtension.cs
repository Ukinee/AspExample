using Ukinee.Ddd.Client.SignalR.Dsl;
using Ukinee.Ddd.Client.Synchronization.SignalR.Dsl;
using Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Dsl;
using Ukinee.Ddd.Client.Synchronization.Transport.HttpClient.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.InMemory.Dsl;
using Ukinee.Ddd.Common.Transport.HttpClient.Dsl;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.Storage.Authorization.Tests.Extensions;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Extensions;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Services;
using Ukinee.Users.Domain.Models.Contracts;
using Ukinee.Users.Startup;

namespace AspExample;

public static class SetupExampleClientExtension
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection RegisterExampleClient<THub>(IConfigurationManager configuration, ServerConfig config)
        {
            var mediatrOptions = new MediatRConfig {
                AssembliesToScanHandlers = [typeof(SetupAuthServerServices).Assembly]
            };

            var userConfig = new UserConfig {
                TokenOptionsSectionName = UserOptionsConfig.SectionName,
                TokenOptionsFilePath = UserOptionsConfig.SecretPath,
                DatabaseName = config.DatabaseName,
            };

            var policy = new RegistrationPolicy()
                .Ignore<IDisposable>()
                .AllowMultiple(typeof(IDatabaseFeature<>));

            serviceCollection.SetupCommonServices(mediatrOptions);
            serviceCollection.SetupUsers(configuration, userConfig);

            serviceCollection
                .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
                .AddScoped<IUserContextProvider, HttpUserContextProvider>();

            serviceCollection
                .RegisterModule<ExampleTag>()
                // .DatabaseDatasource.Register<ExampleDbContext>(dbConfigurator => dbConfigurator
                //     .Configure((sp, builder) => { })
                // )
                .ApiDatasource.Register(httpClientBuilder => { })
                .Entity<AnnouncementIdentifier, Announcement>(entityDefinition => entityDefinition
                    .InMemoryStoreContext(contextConfigurator => contextConfigurator
                        .Ddd.RegisterAsSynchronizationLeaf(accessConfigurator => accessConfigurator
                            .AllowAllAccess()
                        )
                    )
                    .ApiTransportContext(contextConfigurator => contextConfigurator
                        .Ddd.Register<AnnouncementResponse>(dddConfigurator => dddConfigurator
                            .WithMapper<AnnouncementMapService>()
                            .AddCreateFeature<CreateAnnouncementRequest>()
                            .AddUpdateFeature<UpdateAnnouncementContentsRequest>()
                            .AddLeafSynchronization()
                        )
                        .SignalRNotificationClient.Register<ExampleTag>(notificationClient => notificationClient
                            .RegisterSynchronizationNotificationSource()
                        )
                    )
                )
                .Build(policy);

            return serviceCollection;
        }
    }
}
