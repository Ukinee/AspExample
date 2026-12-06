using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.SignalR.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Transport.HttpClient.Dsl;
using Ukinee.Ddd.Common.Transport.HttpClient.Services;
using Ukinee.Ddd.DependencyInjection.Core;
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

            serviceCollection
                .RegisterModule<TestingTag>()
                .ApiDatasource.Register(httpClientBuilder =>
                    {
                        httpClientBuilder
                            .ConfigureHttpClient(client =>
                                {
                                    client.Timeout = TimeSpan.FromMinutes(3);
                                    client.BaseAddress = new Uri(config.ServerBaseAddress);
                                }
                            )
                            .AddHttpMessageHandler<UserTokenCredentialsHttpInterceptor>()
                            .AddDefaultLogger()
                            .SetHandlerLifetime(TimeSpan.FromMinutes(3));
                    }
                )
                .Entity<AnnouncementIdentifier, Announcement>(entityConfigurator => entityConfigurator
                    .ApiTransportContext(contextConfigurator => contextConfigurator
                        .Ddd.Register<AnnouncementResponse>(dddConfigurator => dddConfigurator
                            .WithMapper<AnnouncementMapService>()
                            .AddCreateFeature<CreateAnnouncementRequest>()
                            .AddUpdateFeature<UpdateAnnouncementContentsRequest>()
                        )
                        .SignalRNotificationClient.Register<THub>(signalRConfigurator => signalRConfigurator
                            // .RegisterSynchronizationNotificationSource()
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
                        .SignalRNotificationClient.Register<THub>(signalRConfigurator => signalRConfigurator
                            // .RegisterSynchronizationNotificationSource()
                        )
                    )
                )
                .Entity<CookieIdentifier, Cookie>(entityConfigurator => entityConfigurator
                    .ApiTransportContext(contextConfigurator => contextConfigurator
                        .Ddd.Register<CookieResponse>(dddConfigurator => dddConfigurator
                            .WithMapper<CookieMapService>()
                            .AddCreateFeature<CreateCookieRequest>()
                            .AddUpdateFeature<UpdateCookieRequest>()
                        )
                        .SignalRNotificationClient.Register<THub>(signalRConfigurator => signalRConfigurator)
                    )
                )
                .Build(registrationPolicy);

            return serviceCollection;
        }
    }
}
