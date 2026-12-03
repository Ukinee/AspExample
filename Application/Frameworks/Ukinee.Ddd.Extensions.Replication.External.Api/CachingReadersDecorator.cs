using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Replication.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.External.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Replication.External.Api;

// public class RemoteEntityReaderDecorator<TIdentifier, TEntity>(
//     IReplicaRepository<TIdentifier, TEntity> replica,
//     IRemoteEntityReader<TIdentifier, TEntity> inner
// ) : IRemoteEntityReader<TIdentifier, TEntity>
// where TIdentifier : struct
// where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
// {
//     public async Task<TEntity?> FindByIdAsync(UserContext userContext, TIdentifier identifier, CancellationToken cancellationToken)
//     {
//         var innerResult = await inner.FindByIdAsync(userContext, identifier, cancellationToken);
//
//         if (innerResult == null)
//             await replica.MarkNotExists(identifier);
//
//         return innerResult;
//     }
//
//     public async IAsyncEnumerable<TEntity> FindManyByIdAsync(
//         UserContext userContext,
//         IReadOnlyCollection<TIdentifier> identifiers,
//         [EnumeratorCancellation] CancellationToken cancellationToken
//     )
//     {
//         var foundIdentifiers = new HashSet<TIdentifier>();
//
//         await foreach (var entity in inner.FindManyByIdAsync(userContext, identifiers, cancellationToken))
//         {
//             cancellationToken.ThrowIfCancellationRequested();
//             foundIdentifiers.Add(entity.Identifier);
//
//             yield return entity;
//         }
//
//         var missingIdentifiers = identifiers.Where(identifier => foundIdentifiers.Contains(identifier));
//
//         await replica.MarkNotExists(missingIdentifiers);
//     }
//
//     public async Task<IReadOnlyDictionary<TIdentifier, TEntity>> GetManyByIdAsync(
//         UserContext userContext,
//         IReadOnlyCollection<TIdentifier> identifiers,
//         CancellationToken cancellationToken
//     )
//     {
//         var innerResult = await inner.GetManyByIdAsync(userContext, identifiers, cancellationToken);
//
//         await replica.Upsert(innerResult.Values);
//
//         return innerResult;
//     }
// }
