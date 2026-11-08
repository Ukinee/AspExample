using System.Diagnostics;
using System.Net;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.External.Api.Domain;
using Ukinee.Infrastructure.Ddd.External.Api.Domain.ValueObjects;
using Ukinee.Infrastructure.Ddd.External.Api.Utils;
using Ukinee.Infrastructure.Ddd.External.Contracts;
using Ukinee.Infrastructure.Ddd.External.Domain;
using Ukinee.Infrastructure.Ddd.Synchronization.Contracts;
using Ukinee.Infrastructure.Json.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.External.Api.GatewayServices;

public class ExternalEntitySynchronizer<TTag, TIdentifier, TEntity, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IJsonOptionsProvider<ExternalGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
) : ExternalGatewayBase<TTag, TIdentifier, TEntity>(jsonOptionsProvider, httpClientFactory), IEntityResyncService<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct, IRouteParams
where TResponse : class
{
    public async Task CatchUpOrResync<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>
    {
        try
        {
            await CatchUpInternal(userContext, target, cancellationToken);
        }
        catch (HttpRequestException e) when (e.StatusCode is HttpStatusCode.Gone)
        {
            await ClearAndResync(userContext, target, cancellationToken);
        }
    }

    public async Task CatchUp<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>
    {
        await CatchUpInternal(userContext, target, cancellationToken);
    }

    public async Task ClearAndResync<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>
    {
        await target.Clear(cancellationToken);

        var requestUri = RelationalPathUtils.FindAll<TEntity>();
        using var request = CreateRequest(userContext, HttpMethod.Get, requestUri);

        var responses = ReadJsonStreamAsync<TResponse>(request, cancellationToken);
        var entities = mapService.Map(responses, cancellationToken);
        await target.Upsert(entities, cancellationToken);
    }

    private async Task CatchUpInternal<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>
    {
        SyncResponse<TIdentifier, TResponse> response;

        do
        {
            var syncCursor = await target.GetLastKnownCursor(cancellationToken);

            var requestUrl = RelationalPathUtils.Sync<TEntity>(syncCursor.ToTemplate());

            using var request = CreateRequest(userContext, HttpMethod.Get, requestUrl);

            response = (await ReadJsonAsync<SyncResponse<TIdentifier, TResponse>>(request, allowNotFound: false, cancellationToken))!;

            var entities = await mapService.Map(response.Upsert, cancellationToken);

            var entityResponse = new SyncResponse<TIdentifier, TEntity> {
                Deleted = response.Deleted,
                Upsert = entities,
                NextCursor = response.NextCursor,
                HasMore = response.HasMore,
            };

            await target.ApplyBatch(entityResponse, cancellationToken);

            Debug.Assert(
                await target.GetLastKnownCursor(cancellationToken) == response.NextCursor,
                "ApplyBatch must persist NextCursor atomically with data"
            );
        }
        while (response.HasMore);
    }
}
