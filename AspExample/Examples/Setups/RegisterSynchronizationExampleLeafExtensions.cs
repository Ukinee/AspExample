using Ukinee.Ddd.Client.SignalR.Dsl;
using Ukinee.Ddd.Client.Synchronization.SignalR.Contracts;
using Ukinee.Ddd.Client.Synchronization.SignalR.Dsl;
using Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Dsl;
using Ukinee.Ddd.Client.Synchronization.Transport.HttpClient.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.InMemory.Dsl;
using Ukinee.Ddd.Common.Transport.HttpClient.Dsl;
using Ukinee.Dsl.Core.Core;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;

namespace AspExample.Examples.Setups;

public static class RegisterSynchronizationExampleLeafExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection RegisterSynchronizationExampleLeaf<THub>(IConfigurationManager configuration, ClientConfig config)
        {
            var mediatrOptions = new MediatRConfig {
                AssembliesToScanHandlers = [typeof(RegisterSynchronizationExampleLeafExtensions).Assembly]
            };

            var policy = new RegistrationPolicy()
                    .Ignore<IDisposable>()
                    .AllowMultiple(typeof(IDatabaseFeature<>))
                ;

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
                    .InMemoryStoreContext(contextConfigurator => contextConfigurator
                        .Ddd.RegisterAsSynchronizationLeaf(accessConfigurator => accessConfigurator
                            .AllowAllAccess()
                        )
                    )
                )
                .ShowDebugString(singleIndentation: " ", visitableNodeTypes : NodeTypes.All)
                .Build(policy);

            serviceCollection.SetupCommonServices(mediatrOptions);

            return serviceCollection;
        }
    }
}
