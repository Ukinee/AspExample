using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Transport.Contracts;

public interface IExternalGatewayReader<in TIdentifier, TResponse>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public Task<TResponse?> FindByIdAsync(
        UserContext? userContext,
        TIdentifier identifier,
        CancellationToken cancellationToken
    );

    public IAsyncEnumerable<TResponse> FindManyByIdAsync(
        UserContext? userContext,
        IEnumerable<TIdentifier> identifiers,
        CancellationToken cancellationToken
    );

    public IAsyncEnumerable<TResponse> GetAllAsync(
        UserContext? userContext,
        CancellationToken cancellationToken
    );
}

public interface IExternalGatewayRemover<in TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public Task DeleteAsync(
        UserContext userContext,
        IReadOnlyCollection<TIdentifier> identifiers,
        CancellationToken cancellationToken
    );
}

public interface IExternalGatewayUpdater<TIdentifier, TUpdatePayload, TResponse>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public Task<TResponse?> UpdateAsync(
        UserContext userContext,
        TIdentifier identifier,
        TUpdatePayload updatePayload,
        CancellationToken cancellationToken
    );

    public Task<IReadOnlyCollection<TResponse>> UpdateAsync(
        UserContext userContext,
        IReadOnlyCollection<UpdateEntityRequest<TIdentifier, TUpdatePayload>> payloads,
        CancellationToken cancellationToken
    );
}

public interface IExternalGatewayCreator<TIdentifier, TCreatePayload, TResponse>
{
    public Task<IReadOnlyCollection<TResponse>> CreateAsync(
        UserContext userContext,
        IReadOnlyCollection<TCreatePayload> payloads,
        CancellationToken cancellationToken
    );
}

public interface IExternalGatewayEnsureExistsCreator<TIdentifier, TCreatePayload, TResponse>
{
    public Task<IReadOnlyCollection<TResponse>> EnsureExistsAsync(
        UserContext userContext,
        IReadOnlyCollection<EnsureExistsRequest<TIdentifier, TCreatePayload>> payloads,
        CancellationToken cancellationToken
    );
}
