using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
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

public class HttpGatewayReader<TTag, TIdentifier, TEntity, TResponse>(
    IJsonOptionsProvider<TransportGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
) : HttpGatewayBase<TTag, TIdentifier, TEntity>(jsonOptionsProvider, httpClientFactory), IExternalGatewayReader<TIdentifier, TResponse>
where TIdentifier : struct, IRouteParams, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
where TResponse : class
{
    public async Task<TResponse?> FindByIdAsync(
        UserContext? userContext,
        TIdentifier identifier,
        CancellationToken cancellationToken
    )
    {
        var requestUri = RelationalPathUtils.Find<TEntity>(identifier.GetPath());
        using var request = CreateRequest(userContext, HttpMethod.Get, requestUri);

        return await ReadJsonAsync<TResponse>(request, true, cancellationToken);
    }

    public async IAsyncEnumerable<TResponse> FindManyByIdAsync(
        UserContext? userContext,
        IEnumerable<TIdentifier> identifiers,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var requestUri = RelationalPathUtils.FindMany<TEntity>();
        var payload = new SearchByIdsRequest<TIdentifier> { Identifiers = identifiers.ToList() };
        using var request = CreateJsonRequest(userContext, HttpMethod.Post, requestUri, payload);

        await foreach (var dto in ReadJsonStreamAsync<TResponse>(request, cancellationToken))
            yield return dto;
    }

    public async IAsyncEnumerable<TResponse> GetAllAsync(
        UserContext? userContext,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var requestUri = RelationalPathUtils.FindAll<TEntity>();
        using var request = CreateRequest(userContext, HttpMethod.Get, requestUri);

        await foreach (var dto in ReadJsonStreamAsync<TResponse>(request, cancellationToken))
            yield return dto;
    }

    public async Task DeleteAsync(
        UserContext userContext,
        IReadOnlyCollection<TIdentifier> identifiers,
        CancellationToken cancellationToken
    )
    {
        var requestUri = RelationalPathUtils.DeleteMany<TEntity>();
        using var request = CreateJsonRequest(userContext, HttpMethod.Delete, requestUri, identifiers);

        await SendNoResponseAsync(request, cancellationToken);
    }
}
