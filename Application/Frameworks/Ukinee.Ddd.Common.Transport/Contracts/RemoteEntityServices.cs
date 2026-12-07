using System;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;

namespace Ukinee.Ddd.Common.Transport.Contracts;

public interface ITransportReader<TIdentifier, TEntity> : ITransportEntityReader<TIdentifier, TEntity>, ITransportAllEntityReader<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;

public interface ITransportEntityReader<TIdentifier, TEntity> : IEntityReader<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;

public interface ITransportAllEntityReader<TIdentifier, TEntity> : IAllEntityReader<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;

public interface ITransportEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload> : IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;

public interface ITransportEntityCreator<TEntity, in TCreatePayload> : IEntityCreator<TEntity, TCreatePayload>
where TEntity : IEntity;

public interface ITransportEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload> : IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
where TEntity : IEntity<TIdentifier>;

public interface ITransportEntityRemover<in TIdentifier, in TEntity> : IEntityRemover<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>;
