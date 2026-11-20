using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Features;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Services;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Dsl;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;

public static class VersioningDatabaseDataSourceFactoryExtensions
{
    extension<TTag, TContext>(DatabaseDataSourceFactory<TTag, TContext> factory)
    {
        public DatabaseDataSourceFactory<TTag, TContext> SetVersioning<T>()
        where T : class, IVersionStrategy<TTag>
        {
            factory.Feature.Versioning.Clear();

            IEnumerable<ServiceDescriptor> descriptors = [
                ..PayloadHelper.Singleton<IVersionStrategy<TTag>, T>(),
                ..PayloadHelper.Singleton<SaveChangesVersionInterceptor<TTag>>(),
                ..PayloadHelper.Singleton<IDatabaseFeature<TTag>, VersioningDatabaseFeature<TTag>>(),
            ];

            factory.Feature.Versioning.AddRange(descriptors);

            return factory;
        }
    }
}
