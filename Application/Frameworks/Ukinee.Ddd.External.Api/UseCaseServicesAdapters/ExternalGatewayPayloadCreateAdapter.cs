using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.External.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.External.Api.UseCaseServicesAdapters;

public class ExternalGatewayPayloadCreateAdapter<TIdentifier, TEntity, TCreatePayload, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IExternalGatewayCreator<TIdentifier, TCreatePayload, TResponse> externalGatewayCreator
) : IRemoteEntityCreator<TEntity, TCreatePayload>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>
{
    public async Task<TEntity> CreateAsync(UserContext userContext, TCreatePayload payload, CancellationToken cancellationToken)
    {
        var response = await CreateAsync(userContext, [payload], cancellationToken);

        return response.Single();
    }

    public async Task<IReadOnlyCollection<TEntity>> CreateAsync(
        UserContext userContext,
        IReadOnlyCollection<TCreatePayload> payloads,
        CancellationToken cancellationToken
    )
    {
        var response = await externalGatewayCreator.CreateAsync(userContext, payloads, cancellationToken);

        return await mapService.Map(response, cancellationToken);
    }
}

public class ExternalGatewayPayloadEnsureExistsAdapter<TIdentifier, TEntity, TCreatePayload, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IExternalGatewayEnsureExistsCreator<TIdentifier, TCreatePayload, TResponse> externalGatewayCreator
) : IRemoteEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>
{
    public async Task<TEntity> GetOrCreateAsync(UserContext userContext, TIdentifier identifier, TCreatePayload payload, CancellationToken cancellationToken)
    {
        var getOrCreateRequest = new GetOrCreateRequest<TIdentifier, TCreatePayload> {
            Identifier = identifier,
            Payload = payload,
        };

        var response = await GetOrCreateAsync(userContext, [getOrCreateRequest], cancellationToken);

        return response.Single();
    }

    public async Task<IReadOnlyCollection<TEntity>> GetOrCreateAsync(
        UserContext userContext,
        IReadOnlyCollection<GetOrCreateRequest<TIdentifier, TCreatePayload>> payloads,
        CancellationToken cancellationToken
    )
    {
        var response = await externalGatewayCreator.EnsureExistsAsync(userContext, payloads, cancellationToken);

        return await mapService.Map(response, cancellationToken);
    }
}
