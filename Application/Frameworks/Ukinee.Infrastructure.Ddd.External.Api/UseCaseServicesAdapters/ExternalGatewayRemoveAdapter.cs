using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.External.Api.Domain.Contracts;
using Ukinee.Infrastructure.Ddd.External.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.External.Api.UseCaseServicesAdapters;

public class ExternalGatewayRemoveAdapter<TIdentifier, TEntity>(IExternalGatewayRemover<TIdentifier> externalGateway) : IRemoteEntityRemover<TIdentifier, TEntity>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>
{
    public async Task RemoveAsync(UserContext userContext, IReadOnlyCollection<TEntity> entities, CancellationToken cancellationToken)
    {
        await externalGateway.DeleteAsync(userContext, entities.Select(e => e.Identifier).ToArray(), cancellationToken);
    }

    public async Task RemoveAsync(UserContext userContext, IReadOnlyCollection<TIdentifier> identifiers, CancellationToken cancellationToken)
    {
        await externalGateway.DeleteAsync(userContext, identifiers, cancellationToken);
    }
}
