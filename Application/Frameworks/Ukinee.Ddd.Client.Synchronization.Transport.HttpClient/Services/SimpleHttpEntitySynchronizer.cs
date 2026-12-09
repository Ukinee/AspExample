using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain.ValueObjects;
using Ukinee.Ddd.Common.Transport.HttpClient.Utils;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Infrastructure.Json.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.Transport.HttpClient.Services;

public class SimpleHttpEntitySynchronizer<TTag, TIdentifier, TEntity, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IJsonOptionsProvider<TransportGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
) : HttpEntitySynchronizerBase<TTag, TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>, TResponse>(mapService, jsonOptionsProvider, httpClientFactory)
where TIdentifier : struct, IRouteParams
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TResponse : class
{
    protected override string GetRequestUrl(SyncCursor syncCursor)
    {
        var requestUrl = RelationalPathUtils.Sync<TEntity>(syncCursor.ToTemplate());

        return requestUrl;
    }
}
