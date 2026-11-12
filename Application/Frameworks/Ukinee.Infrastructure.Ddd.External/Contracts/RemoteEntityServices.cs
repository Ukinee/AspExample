using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.UseCaseServices.Contracts;

namespace Ukinee.Infrastructure.Ddd.External.Api.Domain.Contracts;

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