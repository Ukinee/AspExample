using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.Domain.ValueObjects;
using Ukinee.Ddd.External.Api.Utils;
using Ukinee.Ddd.External.Contracts;
using Ukinee.Infrastructure.Json.Contracts;

namespace Ukinee.Ddd.Extensions.Replication.External.Api;

public class SyncHttpEntitySynchronizer<TTag, TIdentifier, TEntity, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IJsonOptionsProvider<ExternalGatewayTag> jsonOptionsProvider,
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
