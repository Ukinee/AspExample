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

public class HttpGatewayRemover<TTag, TIdentifier, TEntity>(
    IJsonOptionsProvider<TransportGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
) : HttpGatewayBase<TTag, TIdentifier, TEntity>(jsonOptionsProvider, httpClientFactory), IExternalGatewayRemover<TIdentifier>
where TIdentifier : struct, IRouteParams, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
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
