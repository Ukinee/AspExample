using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.EventBus.Contracts;

namespace Ukinee.Ddd.Common.EventBus.Startup;

public static class SetupMediatRExtension
{
    public static IServiceCollection SetupSignalBus(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddScoped<INotificationDispatcher, NotificationDispatcher>()
            .AddScoped<INotificationDispatchStrategy, WhenAllNotificationDispatchStrategy>()
            ;


        return serviceCollection;
    }
}
