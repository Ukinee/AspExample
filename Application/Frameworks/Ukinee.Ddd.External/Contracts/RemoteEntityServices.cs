using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;

namespace Ukinee.Ddd.External.Contracts;

public interface IRemoteReader<TIdentifier, TEntity> : IRemoteEntityReader<TIdentifier, TEntity>, IRemoteAllEntityReader<TIdentifier, TEntity>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>;

public interface IRemoteEntityReader<TIdentifier, TEntity> : IEntityReader<TIdentifier, TEntity>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>;

public interface IRemoteAllEntityReader<TIdentifier, TEntity> : IAllEntityReader<TIdentifier, TEntity>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>;

public interface IRemoteEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload> : IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>;

public interface IRemoteEntityCreator<TEntity, in TCreatePayload> : IEntityCreator<TEntity, TCreatePayload>
where TEntity : IEntity;

public interface IRemoteEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload> : IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TEntity : IEntity<TIdentifier>;

public interface IRemoteEntityRemover<in TIdentifier, in TEntity> : IEntityRemover<TIdentifier, TEntity>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>;
