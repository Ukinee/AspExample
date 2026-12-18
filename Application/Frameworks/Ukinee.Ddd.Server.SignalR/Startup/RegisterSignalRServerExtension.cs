using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.SignalR.Domain;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Ddd.Server.SignalR.UseCases;

namespace Ukinee.Ddd.Server.SignalR.Startup;

public static class RegisterSignalRServerExtension
{
    public static IServiceCollection RegisterLocalSignalRServer<THub>(this IServiceCollection services)
    where THub : HubBase
    {
        services.AddSignalR();

        services
            .AddSingleton<ISignalRConnectionStateStore, LocalSignalRConnectionStateStore>()
            .AddSingleton<IAbortSignalRConnectionUseCase, LocalAbortSignalRConnectionUseCase>()
            ;

        services
            .AddSingleton<HubSessionStore>()
            .AddTransient<IDomainEventHandler<UserContextChangedNotification>, UserContextChangedNotificationHandler<THub>>()
            ;

        return services;
    }
}
