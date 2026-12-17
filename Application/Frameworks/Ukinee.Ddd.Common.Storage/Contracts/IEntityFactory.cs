using Ukinee.Ddd.Common.Entities;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.Contracts;

public interface ICreateEntityFactory<in TCreatePayload, out TEntity>
where TEntity : class, IEntity
{
    public TEntity Create(UserContext userContext, TCreatePayload payload);
}

public interface IEntityAsyncCreateFactory<in TCreatePayload, TEntity>
where TEntity : class, IEntity
{
    public ValueTask<TEntity> CreateAsync(UserContext userContext, TCreatePayload payload, CancellationToken cancellationToken);
}

public interface IUpdateEntityFactory<in TUpdatePayload, TEntity>
where TEntity : class, IEntity
{
    public TEntity Update(UserContext userContext, TEntity old, TUpdatePayload payload);
}

public interface IEntityEnsureExistsIdentifierFactory<out TIdentifier, TEntity, in TCreatePayload>
where TEntity : IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public TIdentifier CreateIdentifier(UserContext userContext, TCreatePayload payload);
}
