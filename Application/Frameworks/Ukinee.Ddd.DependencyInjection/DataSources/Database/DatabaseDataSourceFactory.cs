using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Features;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Services;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.DependencyInjection.DataSources.Database;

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

    public DatabaseDataSourceFactory<TTag, TContext> SetVersioning<T>()
    where T : class, IVersionStrategy<TTag>
    {
        Feature.Versioning.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Singleton<IVersionStrategy<TTag>, T>(),
            ..PayloadHelper.Singleton<SaveChangesVersionInterceptor<TTag>>(),
            ..PayloadHelper.Singleton<IDatabaseFeature<TTag>, VersioningDatabaseFeature<TTag>>(),
        ];

        Feature.Versioning.AddRange(descriptors);

        return this;
    }
}
