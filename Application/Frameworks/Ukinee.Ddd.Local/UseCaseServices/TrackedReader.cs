using System.Runtime.CompilerServices;
using Ardalis.Specification;
using Ukinee.DbAccess.Extensions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Extensions;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.Utils.Extensions;
using Ukinee.Ddd.Local.Authorization.Contracts;
using Ukinee.Ddd.Local.Repositories;
using Ukinee.Ddd.Local.UseCaseServices.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.UseCaseServices;

public class TrackedReader<TIdentifier, TEntity>(
    ITrackedRepository<TIdentifier, TEntity> repository,
    IEntityReadAccessExpressionProvider<TIdentifier, TEntity> accessValidator
) : ITrackedReader<TIdentifier, TEntity>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>
{
    public async Task<TEntity?> FindByIdAsync(UserContext userContext, TIdentifier identifier, CancellationToken cancellationToken)
    {
        var filter = await accessValidator.GetReadExpression(userContext);

        var specification = Specification
            .For<TEntity>()
            .WhereIdEquals(identifier)
            .Specification;

        return await repository.FindAsync(specification, filter, cancellationToken);
    }

    public async IAsyncEnumerable<TEntity> FindManyByIdAsync(
        UserContext userContext,
        IReadOnlyCollection<TIdentifier> identifiers,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var filter = await accessValidator.GetReadExpression(userContext);

        var specification = Specification
            .For<TEntity>()
            .WhereIdIn(identifiers)
            .Specification;

        await foreach (var item in repository.FindManyAsync(specification, filter, cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            yield return item;
        }
    }

    public async Task<IReadOnlyDictionary<TIdentifier, TEntity>> GetManyByIdAsync(
        UserContext userContext,
        IReadOnlyCollection<TIdentifier> identifiers,
        CancellationToken cancellationToken
    )
    {
        var identifiersCollection = identifiers.AsCollection();

        var result = await FindManyByIdAsync(userContext, identifiersCollection, cancellationToken)
            .ToDictionaryAsync(e => e.Identifier, cancellationToken: cancellationToken);

        if (result.Count != identifiersCollection.Count)
            throw new EntityNotFoundException<TIdentifier, TEntity>(identifiersCollection.Except(result.Keys));

        return result;
    }

    public async IAsyncEnumerable<TEntity> GetAllAsync(UserContext userContext, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var filter = await accessValidator.GetReadExpression(userContext);

        var specification = Specification.For<TEntity>().Specification;

        var enumerable = repository.FindManyAsync(specification, filter, cancellationToken);

        await foreach (var item in enumerable)
        {
            cancellationToken.ThrowIfCancellationRequested();

            yield return item;
        }
    }

    public async Task<TEntity?> FindAsync(UserContext userContext, Specification<TEntity> specification, CancellationToken cancellationToken)
    {
        var filter = await accessValidator.GetReadExpression(userContext);

        var result = await repository.FindAsync(specification, filter, cancellationToken);

        return result;
    }

    public async IAsyncEnumerable<TEntity> FindManyAsync(
        UserContext userContext,
        Specification<TEntity> specification,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var filter = await accessValidator.GetReadExpression(userContext);
        var result = repository.FindManyAsync(specification, filter, cancellationToken);

        await foreach (var item in result)
        {
            cancellationToken.ThrowIfCancellationRequested();

            yield return item;
        }
    }
}
