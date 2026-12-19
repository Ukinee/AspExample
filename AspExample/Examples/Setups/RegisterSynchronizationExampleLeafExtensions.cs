using Ukinee.Ddd.Client.SignalR.Dsl;
using Ukinee.Ddd.Client.Synchronization.SignalR.Dsl;
using Ukinee.Ddd.Client.Synchronization.Storage.EfCore.Dsl;
using Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Dsl;
using Ukinee.Ddd.Client.Synchronization.Transport.HttpClient.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.EventBus.Startup;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.Common.Storage.InMemory.Dsl;
using Ukinee.Ddd.Common.Transport.HttpClient.Dsl;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Visitors;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;

namespace AspExample.Examples.Setups;

public static class RegisterSynchronizationExampleLeafExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection RegisterSynchronizationExampleLeaf<THub>(IConfigurationManager configuration, ClientConfig config)
        {
            var policy = new RegistrationPolicy()
                    .Ignore<IDisposable>()
                    .AllowMultiple(typeof(IDatabaseFeature<>))
                ;

            serviceCollection.SetupCommonServices();
            serviceCollection
                .RegisterModule<ExampleTag>()
                .ApiDatasource.Register(httpClientBuilder =>
                    {
                        httpClientBuilder.ConfigureHttpClient(client =>
                            {
                                client.BaseAddress = new Uri($"{config.ServerBaseAddress}/");
                            }
                        );
                    }
                )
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
                            .AddLeafSynchronizationExecutor()
                        )
                        .SignalRNotificationClient.Register<ExampleTag>(notificationClient => notificationClient
                            .RegisterSynchronizationNotificationSource()
                        )
                    )
                )
                .ShowDebugString(singleIndentation: " ", visitableVisitorNodeTypes: VisitorNodeTypes.All)
                .Build(policy);

            return serviceCollection;
        }
    }
}
