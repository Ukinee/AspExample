using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Transport.HttpClient.UseCaseServicesAdapters;

public class ExternalGatewayRemoveAdapter<TIdentifier, TEntity>(IExternalGatewayRemover<TIdentifier> externalGateway) : ITransportEntityRemover<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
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
