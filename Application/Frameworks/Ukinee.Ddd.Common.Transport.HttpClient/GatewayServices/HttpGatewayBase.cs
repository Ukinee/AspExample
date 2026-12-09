using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain.ValueObjects;
using Ukinee.Ddd.Common.Transport.HttpClient.Utils;
using Ukinee.Infrastructure.Json.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Transport.HttpClient.GatewayServices;

public abstract class HttpGatewayBase<TTag, TIdentifier, TEntity>(
    IJsonOptionsProvider<TransportGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
)
where TIdentifier : IRouteParams
where TEntity : class, IEntity<TIdentifier>
{
    protected JsonSerializerOptions JsonOptions => jsonOptionsProvider.Options;

    private System.Net.Http.HttpClient CreateClient() =>
        httpClientFactory.CreateClient(typeof(TTag).Name);

    protected static HttpRequestMessage CreateRequest(
        UserContext? userContext,
        HttpMethod method,
        string requestUri
    )
    {
        var request = new HttpRequestMessage(method, requestUri);

        if (userContext.HasValue)
            request.Options.Set(RequestOptionsKeys.UserContext, userContext.Value);

        return request;
    }

    protected HttpRequestMessage CreateJsonRequest<TBody>(
        UserContext? userContext,
        HttpMethod method,
        string requestUri,
        TBody body
    )
    {
        var request = CreateRequest(userContext, method, requestUri);
        request.Content = JsonContent.Create(body, options: JsonOptions);

        return request;
    }

    protected async Task<TResponse?> ReadJsonAsync<TResponse>(
        HttpRequestMessage request,
        bool allowNotFound,
        CancellationToken cancellationToken
    )
    {
        var client = CreateClient();
        using var response = await client.SendAsync(request, cancellationToken);

        if (allowNotFound && response.StatusCode == HttpStatusCode.NotFound)
            return default;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken);
    }

    protected async IAsyncEnumerable<TResponse> ReadJsonStreamAsync<TResponse>(
        HttpRequestMessage request,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var client = CreateClient();

        using var response = await client.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        await foreach (var dto in response.Content.ReadFromJsonAsAsyncEnumerable<TResponse>(JsonOptions, cancellationToken))
        {
            if (dto is not null)
                yield return dto;
        }
    }

    protected async Task SendNoResponseAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var client = CreateClient();
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
