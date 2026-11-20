using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Local.EfCore.Dsl;

public class DatabaseDataSourceFactory<TTag, TContext>
{
    private ServiceLifetime _serviceLifetime = ServiceLifetime.Scoped;

    public DatabaseDataSourceFactory(DatabaseDataSourceDefinition feature)
    {
        Feature = feature;
    }

    public DatabaseDataSourceDefinition Feature { get; }

    public DatabaseDataSourceFactory<TTag, TContext> ConfigureContext(Action<IServiceProvider, DbContextOptionsBuilder> configuration)
    {
        Feature.Configurations.Add(configuration);

        return this;
    }
}
