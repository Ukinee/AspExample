using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.External.Api.Services;
using Ukinee.Infrastructure.Ddd.Tests.Domain;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Borders;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Cookies;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Extensions;

public class ClientConfig
{
    public required string ServerBaseAddress { get; init; }
}

public static class SetupClientExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection SetupClient<THub>(IConfigurationManager configuration, ClientConfig config, RegistrationPolicy registrationPolicy)
        {
            serviceCollection.AddTransient<UserTokenCredentialsHttpInterceptor>();

            throw new NotImplementedException();
            // serviceCollection
            //     .RegisterModule<TestingTag>()
            //     .Entity<AnnouncementIdentifier, Announcement>(entityDefinition => entityDefinition
            //     )
            //     .ApiDatasource
            //     .Register(httpClientBuilder =>
            //         {
            //             httpClientBuilder
            //                 .ConfigureHttpClient(client =>
            //                     {
            //                         client.Timeout = TimeSpan.FromMinutes(3);
            //                         client.BaseAddress = new Uri(config.ServerBaseAddress);
            //                     }
            //                 )
            //                 .AddHttpMessageHandler<UserTokenCredentialsHttpInterceptor>()
            //                 .AddDefaultLogger()
            //                 .SetHandlerLifetime(TimeSpan.FromMinutes(3));
            //         }
            //     )
            //     .ApiContexts.AddRemoteContext<AnnouncementIdentifier, Announcement>(contextConfigurator => contextConfigurator
            //         .Ddd.Register<AnnouncementResponse>(dddConfigurator => dddConfigurator
            //             .WithMapper<AnnouncementMapService>()
            //             .AddCreateFeature<CreateAnnouncementRequest>()
            //             .AddUpdateFeature<UpdateAnnouncementContentsRequest>()
            //         )
            //         .SignalRClient.Register<THub>(signalRConfigurator => signalRConfigurator
            //             // .RegisterVersionedReplicationSource()
            //         )
            //     )
            //     .ApiContexts.AddRemoteContext<BorderIdentifier, Border>(contextConfigurator => contextConfigurator
            //         .Ddd.Register<BorderResponse>(dddConfigurator => dddConfigurator
            //             .WithMapper<BorderMapService>()
            //             .AddCreateFeature<CreateBorderRequest>()
            //             .AddUpdateFeature<UpdateBorderRequest>()
            //         )
            //         .SignalRClient.Register<THub>(signalRConfigurator => signalRConfigurator
            //             // .RegisterVersionedReplicationSource()
            //         )
            //     )
            //     .ApiContexts.AddRemoteContext<CookieIdentifier, Cookie>(contextConfigurator => contextConfigurator
            //         .Ddd.Register<CookieResponse>(dddConfigurator => dddConfigurator
            //             .WithMapper<CookieMapService>()
            //             .AddCreateFeature<CreateCookieRequest>()
            //             .AddUpdateFeature<UpdateCookieRequest>()
            //         )
            //         .SignalRClient.Register<THub>(signalRConfigurator => signalRConfigurator)
            //     )
            //     .Build(registrationPolicy);

            return serviceCollection;
        }
    }
}
