using Ukinee.AspNetCore.ModuleRegisterer.Refactor.EntityFeatures;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Extensions.Replication.SignalRNotificationClient.Dsl;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;
using Ukinee.Ddd.Extensions.Versioning.Local.InMemory.Dsl;
using Ukinee.Ddd.Extensions.Versioning.SignalR;
using Ukinee.Ddd.External.Api.Dsl;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Dsl;
using Ukinee.Ddd.Local.Extensions.Authorization.Tests.Extensions;
using Ukinee.Ddd.Local.InMemory.Dsl;
using Ukinee.Ddd.SignalR.Client.Dsl;
using Ukinee.Ddd.SignalR.Server.Services;
using Ukinee.Ddd.SignalR.Server.Startup;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Extensions;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Services;
using Ukinee.Users.Domain.Contracts;
using Ukinee.Users.Startup;

namespace AspExample;

public static class SetupExampleClientExtension
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection RegisterExampleClient<THub>(IConfigurationManager configuration, ServerConfig config)
        where THub : HubBase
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
                .AllowMultiple<IApiServerDefinition>()
                .AllowMultiple(typeof(IDatabaseFeature<>))
                .AllowMultiple(typeof(IEntityVersionSaveChangesInterceptor<>));

            serviceCollection.SetupCommonServices(mediatrOptions);
            serviceCollection.SetupUsers(configuration, userConfig);

            serviceCollection
                .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
                .AddScoped<IUserContextProvider, HttpUserContextProvider>();

            serviceCollection.RegisterLocalSignalRServer<THub>();
            
            serviceCollection
                .RegisterModule<ExampleTag>()
                .DatabaseDatasource.Register<ExampleDbContext>(dbConfigurator => dbConfigurator
                    .Configure((sp, builder) => { })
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
