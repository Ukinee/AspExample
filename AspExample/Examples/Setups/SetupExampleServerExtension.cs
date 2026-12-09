using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Ddd.Server.SignalR.Startup;
using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Ddd.Server.Synchronization.ApiServer;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl;
using Ukinee.Ddd.Server.Synchronization.Storage.Postgres.Versioning;
using Ukinee.Dsl.Core.Core;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Users.Domain.Models.Contracts;
using Ukinee.Users.Infrastructure.Services;
using Ukinee.Users.Startup;

namespace AspExample.Examples.Setups;

public class ExampleTag;

public static class SetupExampleServerExtension
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection RegisterExampleServer<THub>(IConfigurationManager configuration, ServerConfig config)
        where THub : HubBase
        {
            var mediatrOptions = new MediatRConfig {
                AssembliesToScanHandlers = [typeof(SetupExampleServerExtension).Assembly]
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

            configuration.AddJsonFile(config.ConnectionStringPath, false);

            serviceCollection
                .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
                .AddScoped<IUserContextProvider, HttpUserContextProvider>();

            serviceCollection.RegisterLocalSignalRServer<THub>();

            serviceCollection
                .RegisterModule<ExampleTag>()
                .DatabaseDatasource.Register<ExampleDbContext>(dbConfigurator => dbConfigurator
                    .RegisterPostgresVersioningSourceOfTruth()
                    .Configure((sp, builder) =>
                        {
                            var connectionString = configuration.GetConnectionString(config.DatabaseName);

                            builder.UseNpgsql(connectionString);
                        }
                    )
                )
                .Entity<AnnouncementIdentifier, Announcement>(entityDefinition => entityDefinition
                    .HardDeletionDatabaseStorageContext(contextConfigurator => contextConfigurator
                        .Ddd.Register(dddConfigurator => dddConfigurator
                            .AllowAllAccess()
                            .AllowAllTagger()
                            .AsSynchronizationSourceOfTruth()
                            .AddCreateFeature<CreateAnnouncementRequest, CreateAnnouncementRequestValidator, AnnouncementFactory>()
                            .AddUpdateFeature<UpdateAnnouncementContentsRequest, UpdateAnnouncementContentsRequestValidator, AnnouncementFactory>()
                        )
                        .ApiServer.Register(
                            config.ApiBaseRoute,
                            apiServerConfigurator => apiServerConfigurator
                                .AddSynchronizationProviderForLeaves()
                                .RegisterCrud<CreateAnnouncementRequest, UpdateAnnouncementContentsRequest>()
                        )
                    )
                )
                .Build(policy);

            return serviceCollection;
        }
    }
}
