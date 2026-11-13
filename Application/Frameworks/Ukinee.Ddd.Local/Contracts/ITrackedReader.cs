using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;

namespace Ukinee.Ddd.Local.UseCaseServices.Contracts;

public interface ITrackedReader<TIdentifier, TEntity> : IEntityReader<TIdentifier, TEntity>, IAllEntityReader<TIdentifier, TEntity>, ISpecificationReader<TIdentifier, TEntity>
where TIdentifier : notnull
where TEntity : class, IEntity<TIdentifier>;
