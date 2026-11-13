using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.EntityFeatures.Ddd.External.Services;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.GatewayServices;
using Ukinee.Ddd.External.Api.Services;
using Ukinee.Infrastructure.Ddd.External.Contracts;

namespace Ukinee.Ddd.DependencyInjection.EntityFeatures.Ddd.External;

public static class RemoteDddBuilderExtension
{
    extension<TTag, TIdentifier, TEntity, TResponse>(ICacheRegisterer<TTag, TIdentifier, TEntity, TResponse> cacheRegisterer)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TResponse : notnull
    {
        public IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse> WithCache(ICacheRegisterer<TIdentifier, TEntity> registerer)
        {
            return cacheRegisterer.WithCache(registerer, []);
        }

        public IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse> WithNoCaching()
        {
            return cacheRegisterer.WithCache(new NoCacheRegisterer<TIdentifier, TEntity>());
        }

        public IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse> WithReadCacheAndEditingInvalidation()
        {
            return cacheRegisterer.WithCache(new ReadCacheAndEditingInvalidationRegisterer<TIdentifier, TEntity>());
        }
    }

    extension<TTag, TIdentifier, TEntity, TResponse>(ICacheRegisterer<TTag, TIdentifier, TEntity, TResponse> cacheRegisterer)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TResponse : class
    {
        public IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse> WithVersionedCaching()
        {
            return cacheRegisterer.WithCache(new EditingUpsertRegisterer<TIdentifier, TEntity>());
        }

        public IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse> WithVersionedCachingAndResync()
        {
            IEnumerable<ServiceDescriptor> extensions = [
                ..PayloadHelper.Singleton<IEntityResyncService<TIdentifier, TEntity>, HttpEntitySynchronizer<TTag, TIdentifier, TEntity, TResponse>>(),
                ..PayloadHelper.Singleton<IEntityResyncService, EntityCacheResyncService<TIdentifier, TEntity>>(),
                ..PayloadHelper.Singleton<IEntityResyncService, EntityCacheResyncService<TIdentifier, TEntity>>(),
            ];

            return cacheRegisterer.WithCache(new EditingUpsertRegisterer<TIdentifier, TEntity>(), extensions);
        }
    }
}
