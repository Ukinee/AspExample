using Ukinee.Ddd.Common.EntityFeatures.Contracts;

// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public record InMemoryEntityDefinition<TTag, TIdentifier, TEntity> : EntityDefinition<TTag, TIdentifier, TEntity>;
    public record HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> : EntityDefinition<TTag, TIdentifier, TEntity>;

    public record SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> : EntityDefinition<TTag, TIdentifier, TEntity>
    where TEntity : IEntityWithSoftDelete<TEntity>;
}
