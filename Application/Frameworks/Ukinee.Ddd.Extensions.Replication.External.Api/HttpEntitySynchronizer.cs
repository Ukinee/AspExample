using System.Diagnostics;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Replication.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.Domain.ValueObjects;
using Ukinee.Ddd.External.Api.GatewayServices;
using Ukinee.Ddd.External.Api.Utils;
using Ukinee.Ddd.External.Contracts;
using Ukinee.Infrastructure.Json.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Replication.External.Api;

public abstract class HttpEntitySynchronizerBase<TTag, TIdentifier, TEntity, TTombstone, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IJsonOptionsProvider<ExternalGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
) : HttpGatewayBase<TTag, TIdentifier, TEntity>(jsonOptionsProvider, httpClientFactory), IEntityResyncService<TIdentifier, TEntity, TTombstone>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct, IRouteParams
where TResponse : class
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    public async Task CatchUp<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : ISyncTarget<TIdentifier, TEntity, TTombstone>
    {
        await CatchUpInternal(userContext, target, cancellationToken);
    }

    public async Task ClearAndResync<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : ISyncTarget<TIdentifier, TEntity, TTombstone>
    {
        await target.Clear(cancellationToken);

        var requestUri = RelationalPathUtils.FindAll<TEntity>(); // todo: to separate endpoint
        using var request = CreateRequest(userContext, HttpMethod.Get, requestUri);

        var responses = ReadJsonStreamAsync<TResponse>(request, cancellationToken);
        var entities = mapService.Map(responses, cancellationToken);
        await target.Upsert(entities, cancellationToken);
    }

    private async Task CatchUpInternal<TTarget>(
        UserContext? userContext,
        TTarget target,
        CancellationToken cancellationToken
    )
    where TTarget : ISyncTarget<TIdentifier, TEntity, TTombstone>
    {
        SyncResponse<TTombstone, TResponse> response;

        do
        {
            var syncCursor = await target.GetLastKnownCursor(cancellationToken);

            var requestUrl = RelationalPathUtils.Sync<TEntity>(syncCursor.ToTemplate());

            using var request = CreateRequest(userContext, HttpMethod.Get, requestUrl);

            response = (await ReadJsonAsync<SyncResponse<TTombstone, TResponse>>(request, allowNotFound: false, cancellationToken))!;

            var entities = await mapService.Map(response.Upsert, cancellationToken);

            var entityResponse = new SyncResponse<TTombstone, TEntity> {
                Tombstones = response.Tombstones,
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
        while (response.HasMore && !cancellationToken.IsCancellationRequested);
    }
}
