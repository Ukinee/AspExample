using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Transport.HttpClient.UseCaseServicesAdapters;

public class ExternalGatewayReaderAdapter<TIdentifier, TEntity, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IExternalGatewayReader<TIdentifier, TResponse> externalGateway
) : ITransportReader<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public IAsyncEnumerable<TEntity> GetAllAsync(UserContext userContext, CancellationToken cancellationToken)
    {
        var responseStream = externalGateway.GetAllAsync(userContext, cancellationToken);

        return mapService.Map(responseStream, cancellationToken);
    }

    public async Task<TEntity?> FindByIdAsync(UserContext userContext, TIdentifier identifier, CancellationToken cancellationToken)
    {
        var response = await externalGateway.FindByIdAsync(userContext, identifier, cancellationToken);

        if (response is null)
            return null;

        return await mapService.Map(response, cancellationToken);
    }

    public IAsyncEnumerable<TEntity> FindManyByIdAsync(UserContext userContext, IReadOnlyCollection<TIdentifier> identifiers, CancellationToken cancellationToken)
    {
        var responseStream = externalGateway.FindManyByIdAsync(userContext, identifiers, cancellationToken);

        return mapService.Map(responseStream, cancellationToken);
    }

    public async Task<IReadOnlyDictionary<TIdentifier, TEntity>> GetManyByIdAsync(
        UserContext userContext,
        IReadOnlyCollection<TIdentifier> identifiers,
        CancellationToken cancellationToken
    )
    {
        var result = await FindManyByIdAsync(userContext, identifiers, cancellationToken)
            .ToDictionaryAsync(x => x.Identifier, cancellationToken: cancellationToken);

        EntityNotFoundException.ThrowIfAnyMissing<TIdentifier, TEntity>(identifiers, result.Keys);

        return result;
    }
}
