using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.Contracts;

public interface ILocalEntityCreator<TEntity, in TCreatePayload> : IEntityCreator<TEntity, TCreatePayload>
where TEntity : IEntity;

public interface ILocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload> : IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TEntity : IEntity<TIdentifier>;

public interface ILocalEntityReader<TIdentifier, TEntity> : IEntityReader<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;

public interface ILocalAllEntityReader<in TIdentifier, out TEntity> : IAllEntityReader<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;

public interface ILocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload> : IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;

public interface ILocalEntityRemover<in TIdentifier, in TEntity> : IEntityRemover<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;

public interface ILocalEntityDeltaUpdater<in TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
{
    public Task<TEntity> Update(UserContext userContext, TIdentifier identifier, Func<TEntity, TEntity> updateFactory, CancellationToken cancellationToken);
}

public interface ILocalSpecificationReader<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
{
    public IAsyncEnumerable<TEntity> FindManyAsync(UserContext userContext, Specification<TEntity> specification, CancellationToken cancellationToken);
    public Task<TEntity?> FindAsync(UserContext userContext, Specification<TEntity> specification, CancellationToken cancellationToken);
}

public interface ILocalReader<TIdentifier, TEntity> :
    ILocalEntityReader<TIdentifier, TEntity>,
    ILocalAllEntityReader<TIdentifier, TEntity>,
    ILocalSpecificationReader<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;
