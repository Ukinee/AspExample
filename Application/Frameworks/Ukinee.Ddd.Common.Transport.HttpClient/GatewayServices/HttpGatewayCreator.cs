using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain.ValueObjects;
using Ukinee.Ddd.Common.Transport.HttpClient.Utils;
using Ukinee.Infrastructure.Json.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Transport.HttpClient.GatewayServices;

public class HttpGatewayCreator<TTag, TIdentifier, TPayload, TEntity, TResponse>(
    IJsonOptionsProvider<TransportGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
) : HttpGatewayBase<TTag, TIdentifier, TEntity>(jsonOptionsProvider, httpClientFactory), 
    IExternalGatewayCreator<TIdentifier, TPayload, TResponse>,
    IExternalGatewayEnsureExistsCreator<TIdentifier, TPayload, TResponse>
where TIdentifier : IRouteParams
where TEntity : class, IEntity<TIdentifier>
where TPayload : ITransportPayload
{
    public async Task<IReadOnlyCollection<TResponse>> CreateAsync(
        UserContext userContext,
        IReadOnlyCollection<TPayload> payloads,
        CancellationToken cancellationToken
    )
    {
        var requestUri = RelationalPathUtils.CreateMany<TEntity, TPayload>();
        using var request = CreateJsonRequest(userContext, HttpMethod.Post, requestUri, payloads);

        return await ReadJsonAsync<List<TResponse>>(request, false, cancellationToken) ?? throw new InvalidOperationException("No response returned.");
    }

    public async Task<IReadOnlyCollection<TResponse>> EnsureExistsAsync(
        UserContext userContext,
        IReadOnlyCollection<TPayload> payloads,
        CancellationToken cancellationToken
    )
    {
        var requestUri = RelationalPathUtils.EnsureExistsMany<TEntity, TPayload>();
        using var request = CreateJsonRequest(userContext, HttpMethod.Post, requestUri, payloads);

        return await ReadJsonAsync<List<TResponse>>(request, false, cancellationToken) ?? throw new InvalidOperationException("No response returned.");
    }
}
