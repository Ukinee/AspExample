using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.UseCases.Contracts;
using Ukinee.Infrastructure.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Infrastructure.Ddd.Common.Utils.Extensions;
using Ukinee.Users;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Common.UseCases;

public class GetEntityUseCase<TIdentifier, TEntity>(
    IAllEntityReader<TIdentifier, TEntity> allEntityReader,
    IEntityReader<TIdentifier, TEntity> entityReader
) : IGetEntityUseCase<TIdentifier, TEntity>, IGetAllEntityUseCase<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct
{
    protected readonly IEntityReader<TIdentifier, TEntity> EntityReader = entityReader;

    public IAsyncEnumerable<TEntity> ExecuteAll(UserContext userContext, CancellationToken cancellationToken) =>
        allEntityReader.GetAllAsync(userContext, cancellationToken);

    public async Task<TEntity> Execute(UserContext userContext, TIdentifier identifier, CancellationToken cancellationToken) =>
        await EntityReader.GetByIdAsync(userContext, identifier, cancellationToken);

    public async Task<TEntity?> Execute(UserContext userContext, TIdentifier? identifier, CancellationToken cancellationToken)
    {
        if (identifier is null)
            return null;

        return await Execute(userContext, identifier.Value, cancellationToken);
    }

    public IAsyncEnumerable<TEntity> ExecuteSoft(UserContext userContext, IReadOnlyCollection<TIdentifier> identifiers, CancellationToken cancellationToken) =>
        EntityReader.FindManyByIdAsync(userContext, identifiers, cancellationToken);

    public async Task<IReadOnlyDictionary<TIdentifier, TEntity>> ExecuteStrict(
        UserContext userContext,
        IReadOnlyCollection<TIdentifier> identifiers,
        CancellationToken ct
    )
    {
        return await EntityReader.GetManyByIdAsync(userContext, identifiers, ct);
    }
}
