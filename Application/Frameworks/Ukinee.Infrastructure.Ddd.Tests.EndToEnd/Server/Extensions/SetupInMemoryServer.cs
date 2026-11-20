using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Ukinee.AspNetCore.ModuleRegisterer.Refactor.EntityFeatures;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.DataSources;
using Ukinee.Ddd.DependencyInjection.DependenciesStartup;
using Ukinee.Ddd.DependencyInjection.EntityFeatures.ApiServer;
using Ukinee.Ddd.DependencyInjection.EntityFeatures.Ddd.Local;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.InMemory.Dsl;
using Ukinee.Ddd.SignalR.Server.Services;
using Ukinee.Ddd.SignalR.Server.Startup;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Domain;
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
    public required string ConntectionStringPath { get; set; }
}

public static class SetupServerServices
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection SetupTestingServer<THub>(IConfigurationManager configuration, ServerConfig config)
        where THub : HubBase
        {
            var mediatrOptions = new MediatRConfig {
                AssembliesToScanHandlers = [typeof(SetupServerServices).Assembly]
            };

            var serConfig = new UserConfig {
                TokenOptionsSectionName = UserOptionsConfig.SectionName,
                TokenOptionsFilePath = UserOptionsConfig.SecretPath,
                DatabaseName = config.DatabaseName
            };

            var policy = RegistrationPolicy.Server;

            serviceCollection.SetupCommonServices(mediatrOptions);
            serviceCollection.SetupUsers(configuration, serConfig);

            serviceCollection
                .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
                .AddScoped<IUserContextProvider, HttpUserContextProvider>();

            serviceCollection.RegisterLocalSignalRServer<THub>();

            var announcementPolicy = AuthorizationPolicyDefinition.GuestReadAndOwnerEdit<AnnouncementIdentifier, Announcement>(identifier => identifier.UserGuid);
            var borderPolicy = AuthorizationPolicyDefinition.AdministratorOnly<BorderIdentifier, Border>();
            var cookiePolicy = TestingAuthorizationPolicyDefinition.VipOwnerOnly<CookieIdentifier, Cookie>(identifier => identifier.UserGuid);

            serviceCollection
                .RegisterModule<ServerTag>()
                .InMemoryContext.AddContext<AnnouncementIdentifier, Announcement>(contextConfigurator => contextConfigurator
                    .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
                        .SetAccessPolicy(announcementPolicy)
                        .AddCreateFeature<CreateAnnouncementRequest, CreateAnnouncementRequestValidator, AnnouncementFactory>()
                        .AddUpdateFeature<UpdateAnnouncementContentsRequest, UpdateAnnouncementContentsRequestValidator, AnnouncementFactory>()
                    )
                    .ApiServer.Register<AnnouncementResponse>(
                        config.ApiBaseRoute,
                        apiServerConfigurator => apiServerConfigurator
                            .RegisterCrud<CreateAnnouncementRequest, UpdateAnnouncementContentsRequest>()
                    )
                    .SignalRServer.Register<THub, AnnouncementResponse>(signalRConfigurator => signalRConfigurator
                        .SetGroupResolver<AnnouncementSignalRRouteResolver>()
                        .SetAccessValidationService<AnnouncementSignalRAccessValidator>()
                    )
                )
                .InMemoryContext.AddContext<BorderIdentifier, Border>(contextConfigurator => contextConfigurator
                    .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
                        .SetAccessPolicy(borderPolicy)
                        .AddCreateFeature<CreateBorderRequest, CreateBorderRequestValidator, BorderFactory>()
                        .AddUpdateFeature<UpdateBorderRequest, UpdateBorderRequestValidator, BorderFactory>()
                    )
                    .ApiServer.Register<BorderResponse>(
                        config.ApiBaseRoute,
                        apiServerConfigurator => apiServerConfigurator
                            .RegisterCrud<CreateBorderRequest, UpdateBorderRequest>()
                    )
                    .SignalRServer.Register<THub, BorderSignalRRequest>(signalRConfigurator => signalRConfigurator
                        .SetGroupResolver<BorderSignalRRouteResolver>()
                        .SetAccessValidationService<BorderSignalRAccessValidator>()
                    )
                )
                .InMemoryContext.AddContext<CookieIdentifier, Cookie>(contextConfigurator => contextConfigurator
                    .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
                        // .SetAccessPolicy(cookiePolicy)
                        .AllowAllAccess()
                        .AddCreateFeature<CreateCookieRequest, CreateCookieRequestValidator, CookieFactory>()
                        .AddUpdateFeature<UpdateCookieRequest, UpdateCookieRequestValidator, CookieFactory>()
                    )
                    .ApiServer.Register<CookieResponse>(
                        config.ApiBaseRoute,
                        apiServerConfigurator => apiServerConfigurator
                            .RegisterCrud<CreateCookieRequest, UpdateCookieRequest>()
                    )
                    .SignalRServer.Register<THub, CookieSignalRRequest>(signalRConfigurator => signalRConfigurator
                        .SetGroupResolver<CookieSignalRRouteResolver>()
                        .SetAccessValidationService<CookieSignalRAccessValidator>()
                    )
                )
                .Build(policy);

            return serviceCollection;
        }
    }
}
