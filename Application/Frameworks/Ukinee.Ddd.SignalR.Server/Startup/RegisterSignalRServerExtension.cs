using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Domain;
using Ukinee.Ddd.SignalR.Server.Services;
using Ukinee.Ddd.SignalR.Server.UseCases;

namespace Ukinee.Ddd.SignalR.Server.Startup;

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
            .AddTransient<INotificationHandler<UserContextChangedNotification>, UserContextChangedNotificationHandler<THub>>()
            ;

        return services;
    }
}
