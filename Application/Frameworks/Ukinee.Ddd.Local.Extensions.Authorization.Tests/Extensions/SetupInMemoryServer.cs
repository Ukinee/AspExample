using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.AspNetCore.ModuleRegisterer.Refactor.EntityFeatures;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Extensions.Replication.SignalR.Dsl;
using Ukinee.Ddd.Extensions.Versioning.SignalR;
using Ukinee.Ddd.External.Api.Dsl;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Dsl;
using Ukinee.Ddd.Local.Extensions.Authorization.AspNetCore.Dsl;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;
using Ukinee.Ddd.Local.Extensions.Authorization.Dsl;
using Ukinee.Ddd.Local.InMemory.Dsl;
using Ukinee.Ddd.SignalR.Client.Dsl;
using Ukinee.Ddd.SignalR.Server.Dsl;
using Ukinee.Ddd.SignalR.Server.Services;
using Ukinee.Ddd.SignalR.Server.Startup;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Borders;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Cookies;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Extensions;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Services;
using Ukinee.Users.Domain.Contracts;
using Ukinee.Users.Startup;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Tests.Extensions;

public static class SetupAuthServerServices
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection SetupAuthTestingServer<THub>(IConfigurationManager configuration, ServerConfig config)
        where THub : HubBase
        {
            var mediatrOptions = new MediatRConfig {
                AssembliesToScanHandlers = [typeof(SetupAuthServerServices).Assembly]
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

            var announcementPolicy = AuthorizationPolicyDefinition.GuestReadAndOwnerEdit<AnnouncementIdentifier, Announcement>(identifier => identifier.UserGuid);
            var borderPolicy = AuthorizationPolicyDefinition.AdministratorOnly<BorderIdentifier, Border>();
            var cookiePolicy = TestingAuthorizationPolicyDefinition.VipOwnerOnly<CookieIdentifier, Cookie>(identifier => identifier.UserGuid);

            serviceCollection
                .RegisterModule<ServerTag>()
                .Entity<AnnouncementIdentifier, Announcement>(entityDefinition => entityDefinition
                        .InMemoryStoreContext(contextConfigurator => contextConfigurator
                            .Ddd.Register(dddConfigurator => dddConfigurator
                                    .SetAccessProvidersAndTaggerFromPolicy(announcementPolicy)
                                    .AddCreateFeature<CreateAnnouncementRequest, CreateAnnouncementRequestValidator, AnnouncementFactory>()
                                    .AddUpdateFeature<UpdateAnnouncementContentsRequest, UpdateAnnouncementContentsRequestValidator, AnnouncementFactory>()
                                //.RegisterVersionedReplicationTarget() // Метод расширения, требует IEntityWithVersion
                            )
                            .ApiServer.Register<AnnouncementResponse>(
                                config.ApiBaseRoute,
                                apiServerConfigurator => apiServerConfigurator
                                    .SetPolicyAuth(announcementPolicy)
                                    .RegisterCrud<CreateAnnouncementRequest, UpdateAnnouncementContentsRequest>()
                            )
                            .SignalRNotificationServer.Register<THub>(signalRConfigurator => signalRConfigurator
                                .SetGroupResolver<AnnouncementSignalRRequestRouteResolver>()
                                .WithImmediateVersionedSink()
                                .AddSubscriptionRequest<AnnouncementSignalRRequest, AnnouncementSignalRAccessValidator, AnnouncementSignalRRequestRouteResolver>()
                            )
                        )
                    // .ApiTransportContext(contextConfigurator => contextConfigurator
                    //     .Ddd.Register<AnnouncementResponse>(dddConfigurator => dddConfigurator
                    //         .WithMapper<AnnouncementMapService>()
                    //         .AddCreateFeature<CreateAnnouncementRequest>()
                    //         .AddUpdateFeature<UpdateAnnouncementContentsRequest>()
                    //     )
                    //     .SignalRNotificationClient.Register<THub>(signalRConfigurator => signalRConfigurator
                    //         .RegisterVersionedReplicationSource()
                    //     )
                    // )
                    // .RegisterReplication()
                    // .MarkAsSourceOfTruth<Remote>()
                    // .MarkReadSourceOfTruth<Remote>()
                    // .RegisterOfflineOutbox(offlineOutboxBuilder => offlineOutboxBuilder
                    //     // может регистрировать отдельные интерфейсы или быть как декоратор вокруг IRemote / транспорта.
                    //     .AddCreateFeature<CreateAnnouncementRequest>()
                    //     .AddUpdateFeature<UpdateAnnouncementContentsRequest>()
                    // )
                )
                .Entity<BorderIdentifier, Border>(entityDefinition => entityDefinition
                    .InMemoryStoreContext(contextConfigurator => contextConfigurator
                        .Ddd.Register(dddConfigurator => dddConfigurator
                            .SetAccessProvidersAndTaggerFromPolicy(borderPolicy)
                            .AddCreateFeature<CreateBorderRequest, CreateBorderRequestValidator, BorderFactory>()
                            .AddUpdateFeature<UpdateBorderRequest, UpdateBorderRequestValidator, BorderFactory>()
                        )
                        .ApiServer.Register<BorderResponse>(
                            config.ApiBaseRoute,
                            apiServerConfigurator => apiServerConfigurator
                                .RegisterCrud<CreateBorderRequest, UpdateBorderRequest>()
                                .SetPolicyAuth(borderPolicy)
                        )
                        .SignalRNotificationServer.Register<THub>(signalRConfigurator => signalRConfigurator
                            .SetGroupResolver<BorderSignalRRequestRouteResolver>()
                            .WithImmediateVersionedSink()
                            .AddSubscriptionRequest<BorderSignalRRequest, BorderSignalRAccessValidator, BorderSignalRRequestRouteResolver>()
                        )
                    )
                )
                .Entity<CookieIdentifier, Cookie>(entityDefinition => entityDefinition
                    .InMemoryStoreContext(contextConfigurator => contextConfigurator
                        .Ddd.Register(dddConfigurator => dddConfigurator
                            .SetAccessProvidersAndTaggerFromPolicy(cookiePolicy)
                            .AddCreateFeature<CreateCookieRequest, CreateCookieRequestValidator, CookieFactory>()
                            .AddUpdateFeature<UpdateCookieRequest, UpdateCookieRequestValidator, CookieFactory>()
                        )
                        .ApiServer.Register<CookieResponse>(
                            config.ApiBaseRoute,
                            apiServerConfigurator => apiServerConfigurator
                                .RegisterCrud<CreateCookieRequest, UpdateCookieRequest>()
                                .SetPolicyAuth(cookiePolicy)
                        )
                        .SignalRNotificationServer.Register<THub>(signalRConfigurator => signalRConfigurator
                            .SetGroupResolver<CookieSignalRRequestRouteResolver>()
                            .WithImmediateSink()
                            .AddSubscriptionRequest<CookieSignalRRequest, CookieSignalRAccessValidator, CookieSignalRRequestRouteResolver>()
                        )
                    )
                )
                .Build(policy);

            // serviceCollection
            //     .RegisterModule<ServerTag>()
            //     .InMemoryContext.AddContext<AnnouncementIdentifier, Announcement>(contextConfigurator => contextConfigurator
            //         .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
            //             .SetAccessProvidersAndTaggerFromPolicy(announcementPolicy)
            //             .AddCreateFeature<CreateAnnouncementRequest, CreateAnnouncementRequestValidator, AnnouncementFactory>()
            //             .AddUpdateFeature<UpdateAnnouncementContentsRequest, UpdateAnnouncementContentsRequestValidator, AnnouncementFactory>()
            //         )
            //         .ApiServer.Register<AnnouncementResponse>(
            //             config.ApiBaseRoute,
            //             apiServerConfigurator => apiServerConfigurator
            //                 .WrapInPolicyAuth(announcementPolicy)
            //                 .RegisterCrud<CreateAnnouncementRequest, UpdateAnnouncementContentsRequest>()
            //         )
            //         .SignalRServer.Register<THub>(signalRConfigurator => signalRConfigurator
            //             .SetGroupResolver<AnnouncementSignalRRequestRouteResolver>()
            //             .AddSubscriptionRequest<AnnouncementSignalRRequest, AnnouncementSignalRAccessValidator, AnnouncementSignalRRequestRouteResolver>()
            //         )
            //     )
            //     .InMemoryContext.AddContext<BorderIdentifier, Border>(contextConfigurator => contextConfigurator
            //         .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
            //             .SetAccessProvidersAndTaggerFromPolicy(borderPolicy)
            //             .AddCreateFeature<CreateBorderRequest, CreateBorderRequestValidator, BorderFactory>()
            //             .AddUpdateFeature<UpdateBorderRequest, UpdateBorderRequestValidator, BorderFactory>()
            //         )
            //         .ApiServer.Register<BorderResponse>(
            //             config.ApiBaseRoute,
            //             apiServerConfigurator => apiServerConfigurator
            //                 .WrapInPolicyAuth(borderPolicy)
            //                 .RegisterCrud<CreateBorderRequest, UpdateBorderRequest>()
            //         )
            //         .SignalRServer.Register<THub>(signalRConfigurator => signalRConfigurator
            //             .SetGroupResolver<BorderSignalRRequestRouteResolver>()
            //             .AddSubscriptionRequest<BorderSignalRRequest, BorderSignalRAccessValidator, BorderSignalRRequestRouteResolver>()
            //         )
            //     )
            //     .InMemoryContext.AddContext<CookieIdentifier, Cookie>(contextConfigurator => contextConfigurator
            //         .Ddd.RegisterAsInMemoryState(dddConfigurator => dddConfigurator
            //             .SetAccessProvidersAndTaggerFromPolicy(cookiePolicy)
            //             .AddCreateFeature<CreateCookieRequest, CreateCookieRequestValidator, CookieFactory>()
            //             .AddUpdateFeature<UpdateCookieRequest, UpdateCookieRequestValidator, CookieFactory>()
            //         )
            //         .ApiServer.Register<CookieResponse>(
            //             config.ApiBaseRoute,
            //             apiServerConfigurator => apiServerConfigurator
            //                 .WrapInPolicyAuth(cookiePolicy)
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
