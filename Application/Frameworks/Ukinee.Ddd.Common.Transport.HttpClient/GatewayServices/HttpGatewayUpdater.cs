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

public class HttpGatewayUpdater<TTag, TIdentifier, TPayload, TEntity, TResponse>(
    IJsonOptionsProvider<TransportGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
) : HttpGatewayBase<TTag, TIdentifier, TEntity>(jsonOptionsProvider, httpClientFactory), IExternalGatewayUpdater<TIdentifier, TPayload, TResponse>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
where TPayload : ITransportPayload
{
    public async Task<TResponse?> UpdateAsync(
        UserContext userContext,
        TIdentifier identifier,
        TPayload updatePayload,
        CancellationToken cancellationToken
    )
    {
        var requestUri = RelationalPathUtils.Update<TEntity, TPayload>(identifier.GetPath());
        using var request = CreateJsonRequest(userContext, HttpMethod.Put, requestUri, updatePayload);

        return await ReadJsonAsync<TResponse>(request, true, cancellationToken);
    }

    public async Task<IReadOnlyCollection<TResponse>> UpdateAsync(
        UserContext userContext,
        IReadOnlyCollection<UpdateEntityRequest<TIdentifier, TPayload>> payloads,
        CancellationToken cancellationToken
    )
    {
        var requestUri = RelationalPathUtils.UpdateMany<TEntity, TPayload>();
        using var request = CreateJsonRequest(userContext, HttpMethod.Put, requestUri, payloads);

        return await ReadJsonAsync<List<TResponse>>(request, false, cancellationToken) ?? throw new InvalidOperationException("No response returned");
    }
}
