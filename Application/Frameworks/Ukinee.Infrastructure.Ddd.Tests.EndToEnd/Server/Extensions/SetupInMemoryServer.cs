using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.AspNetCore.ModuleRegisterer.Refactor.EntityFeatures;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.InMemory.Dsl;
using Ukinee.Ddd.SignalR.Server.Services;
using Ukinee.Ddd.SignalR.Server.Startup;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Borders;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Cookies;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Services;
using Ukinee.Users.Domain.Contracts;
using Ukinee.Users.Startup;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Extensions;

public class ServerTag;

public class ServerConfig
{
    public const string Port = "5002";

    public required string ApiBaseRoute { get; init; }

    public required string DatabaseName { get; init; }
    public required string ConnectionStringPath { get; init; }
}

public static class SetupServerServices
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection SetupAllowAllTestingServer<THub>(IConfigurationManager configuration, ServerConfig config)
        where THub : HubBase
        {
            var mediatrOptions = new MediatRConfig {
                AssembliesToScanHandlers = [typeof(SetupServerServices).Assembly]
            };

            var serConfig = new UserConfig {
                TokenOptionsSectionName = UserOptionsConfig.SectionName,
                TokenOptionsFilePath = UserOptionsConfig.SecretPath,
                DatabaseName = config.DatabaseName,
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
