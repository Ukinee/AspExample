using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.External.Api.Domain;
using Ukinee.Infrastructure.Ddd.External.Api.Domain.ValueObjects;
using Ukinee.Infrastructure.Ddd.External.Api.Utils;
using Ukinee.Infrastructure.Ddd.External.Contracts;
using Ukinee.Infrastructure.Json.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.External.Api.GatewayServices;

public class HttpGatewayRemover<TTag, TIdentifier, TEntity>(
    IJsonOptionsProvider<ExternalGatewayTag> jsonOptionsProvider,
    IHttpClientFactory httpClientFactory
) : HttpGatewayBase<TTag, TIdentifier, TEntity>(jsonOptionsProvider, httpClientFactory), IExternalGatewayRemover<TIdentifier>
where TIdentifier : IRouteParams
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
