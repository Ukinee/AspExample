using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Ddd.Common.UnitOfWork.Implementations;

namespace Ukinee.Ddd.Common.UnitOfWork.Startup;

public static class SetupUnitOfWorkExtension
{
    public static IServiceCollection SetupUnitOfWork(this IServiceCollection services)
    {
        services.AddScoped<UnitOfWorkFactory>();
        services.AddScoped<IUnitOfWorkProvider>(sp => sp.GetRequiredService<UnitOfWorkFactory>());
        services.AddScoped<IUnitOfWorkFactory>(sp => sp.GetRequiredService<UnitOfWorkFactory>());
        
        return services;
    }
}
