using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.External.Contracts;
using Ukinee.Users;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.External.Api.UseCaseServicesAdapters;

public class ExternalGatewayPayloadUpdaterAdapter<TIdentifier, TUpdatePayload, TEntity, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IExternalGatewayUpdater<TIdentifier, TUpdatePayload, TResponse> externalGatewayUpdater
) : IRemoteEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>
{
    public async Task<TEntity> UpdateAsync(UserContext userContext, TIdentifier id, TUpdatePayload payload, CancellationToken cancellationToken)
    {
        var response = await externalGatewayUpdater.UpdateAsync(userContext, id, payload, cancellationToken);

        if (response == null)
            throw new EntityNotFoundException<TIdentifier, TEntity>(id);

        return await mapService.Map(response, cancellationToken);
    }

    public async Task<IReadOnlyCollection<TEntity>> UpdateAsync(
        UserContext userContext,
        IReadOnlyCollection<UpdateEntityRequest<TIdentifier, TUpdatePayload>> payloads,
        CancellationToken cancellationToken
    )
    {
        var response = await externalGatewayUpdater.UpdateAsync(userContext, payloads, cancellationToken);

        var result = await mapService.Map(response, cancellationToken);

        EntityNotFoundException.ThrowIfAnyMissing(payloads, result);

        return result;
    }
}
