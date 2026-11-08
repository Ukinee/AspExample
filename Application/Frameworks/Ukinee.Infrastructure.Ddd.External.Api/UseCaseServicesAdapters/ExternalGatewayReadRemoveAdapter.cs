using System.Runtime.CompilerServices;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.Exceptions;
using Ukinee.Infrastructure.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Infrastructure.Ddd.External.Contracts;
using Ukinee.Infrastructure.Ddd.Local.AccessValidation.Exceptions;
using Ukinee.Infrastructure.Ddd.Synchronization.Contracts;
using Ukinee.Users;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.External.Api.UseCaseServicesAdapters;

public class ExternalGatewayAdapter<TIdentifier, TEntity, TResponse>(
    IMapService<TResponse, TEntity> mapService,
    IExternalGateway<TIdentifier, TResponse> externalGateway
) : IIdentifierReader<TIdentifier, TEntity>, IAllEntityReader<TIdentifier, TEntity>, IEntityRemover<TIdentifier, TEntity>
where TIdentifier : notnull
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

    public async Task<IReadOnlyDictionary<TIdentifier, TEntity>> GetManyByIdAsync(UserContext userContext, IReadOnlyCollection<TIdentifier> identifiers, CancellationToken cancellationToken)
    {
        var result = await FindManyByIdAsync(userContext, identifiers, cancellationToken)
            .ToDictionaryAsync(x => x.Identifier, cancellationToken: cancellationToken);

        EntityNotFoundException.ThrowIfAnyMissing<TIdentifier, TEntity>(identifiers, result.Keys);
        
        return result;
    }

    public async Task RemoveAsync(UserContext userContext, IReadOnlyCollection<TEntity> entities, CancellationToken cancellationToken)
    {
        await externalGateway.DeleteAsync(userContext, entities.Select(e => e.Identifier).ToArray(), cancellationToken);
    }

    public async Task RemoveAsync(UserContext userContext, IReadOnlyCollection<TIdentifier> identifiers, CancellationToken cancellationToken)
    {
        await externalGateway.DeleteAsync(userContext, identifiers, cancellationToken);
    }
}
