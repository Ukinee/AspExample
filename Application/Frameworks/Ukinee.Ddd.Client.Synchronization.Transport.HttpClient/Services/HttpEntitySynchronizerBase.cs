using System.Diagnostics;
using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain.ValueObjects;
using Ukinee.Ddd.Common.Transport.HttpClient.GatewayServices;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Infrastructure.Json.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Client.Synchronization.Transport.HttpClient.Services;

public abstract class HttpEntitySynchronizerBase<TTag, TIdentifier, TEntity, TTombstone, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IJsonOptionsProvider<TransportGatewayTag> jsonOptionsProvider,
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

        throw new NotImplementedException();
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

            var requestUrl = GetRequestUrl(syncCursor);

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

    protected abstract string GetRequestUrl(SyncCursor syncCursor);
}
