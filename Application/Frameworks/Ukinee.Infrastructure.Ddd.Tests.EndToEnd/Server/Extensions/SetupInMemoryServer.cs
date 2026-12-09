using AspExample;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Ddd.Server.SignalR.Startup;
using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Dsl.Core.Core;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Services;
using Ukinee.Users.Domain.Models.Contracts;
using Ukinee.Users.Infrastructure.Services;
using Ukinee.Users.Startup;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Extensions;

public class ServerTag;


public static class SetupServerServices
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection SetupAllowAllTestingServer<THub>(IConfigurationManager configuration, ServerConfig serverConfig)
        where THub : HubBase
        {
            var mediatrOptions = new MediatRConfig {
                AssembliesToScanHandlers = [typeof(SetupServerServices).Assembly]
            };

            var serConfig = new UserConfig {
                TokenOptionsSectionName = UserOptionsConfig.SectionName,
                TokenOptionsFilePath = UserOptionsConfig.SecretPath,
                DatabaseName = serverConfig.DatabaseName,
            };

            var policy = new RegistrationPolicy()
                .Ignore<IDisposable>()
                .AllowMultiple<IApiServerDefinition>()
                .AllowMultiple(typeof(IDatabaseFeature<>));

            serviceCollection.SetupCommonServices(mediatrOptions);
            serviceCollection.SetupUsers(configuration, serConfig);

            serviceCollection
                .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
                .AddScoped<IUserContextProvider, HttpUserContextProvider>();

            serviceCollection.RegisterLocalSignalRServer<THub>();
            throw new NotImplementedException();

            // serviceCollection
            //     .RegisterModule<ServerTag>()
            //     .InMemoryContext.AddContext<AnnouncementIdentifier, Announcement>(contextConfigurator => contextConfigurator
            //         .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
            //             .AllowAllAccess()
            //             .AddCreateFeature<CreateAnnouncementRequest, CreateAnnouncementRequestValidator, AnnouncementFactory>()
            //             .AddUpdateFeature<UpdateAnnouncementContentsRequest, UpdateAnnouncementContentsRequestValidator, AnnouncementFactory>()
            //         )
            //         .ApiServer.Register<AnnouncementResponse>(
            //             config.ApiBaseRoute,
            //             apiServerConfigurator => apiServerConfigurator
            //                 .RegisterCrud<CreateAnnouncementRequest, UpdateAnnouncementContentsRequest>()
            //         )
            //         .SignalRServer.Register<THub>(signalRConfigurator => signalRConfigurator
            //             .SetGroupResolver<AnnouncementSignalRRequestRouteResolver>()
            //             .AddSubscriptionRequest<AnnouncementSignalRRequest, AnnouncementSignalRAccessValidator, AnnouncementSignalRRequestRouteResolver>()
            //         )
            //     )
            //     .InMemoryContext.AddContext<BorderIdentifier, Border>(contextConfigurator => contextConfigurator
            //         .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
            //             .AllowAllAccess()
            //             .AddCreateFeature<CreateBorderRequest, CreateBorderRequestValidator, BorderFactory>()
            //             .AddUpdateFeature<UpdateBorderRequest, UpdateBorderRequestValidator, BorderFactory>()
            //         )
            //         .ApiServer.Register<BorderResponse>(
            //             config.ApiBaseRoute,
            //             apiServerConfigurator => apiServerConfigurator
            //                 .RegisterCrud<CreateBorderRequest, UpdateBorderRequest>()
            //         )
            //         .SignalRServer.Register<THub>(signalRConfigurator => signalRConfigurator
            //             .SetGroupResolver<BorderSignalRRequestRouteResolver>()
            //             .AddSubscriptionRequest<BorderSignalRRequest, BorderSignalRAccessValidator, BorderSignalRRequestRouteResolver>()
            //         )
            //     )
            //     .InMemoryContext.AddContext<CookieIdentifier, Cookie>(contextConfigurator => contextConfigurator
            //         .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
            //             .AllowAllAccess()
            //             .AddCreateFeature<CreateCookieRequest, CreateCookieRequestValidator, CookieFactory>()
            //             .AddUpdateFeature<UpdateCookieRequest, UpdateCookieRequestValidator, CookieFactory>()
            //         )
            //         .ApiServer.Register<CookieResponse>(
            //             config.ApiBaseRoute,
            //             apiServerConfigurator => apiServerConfigurator
            //                 .RegisterCrud<CreateCookieRequest, UpdateCookieRequest>()
            //         )
            //         .SignalRServer.Register<THub>(signalRConfigurator => signalRConfigurator
            //             .SetGroupResolver<CookieSignalRRequestRouteResolver>()
            //             .AddSubscriptionRequest<CookieSignalRRequest, CookieSignalRAccessValidator, CookieSignalRRequestRouteResolver>()
            //         )
            //     )
            //     .Build(policy);

            return serviceCollection;
        }
    }
}
