using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Local.EfCore.Dsl;

public class DatabaseModuleDefinitionBuilder<TTag>(ModuleBuilder<TTag> builder)
{
    public ModuleBuilder<TTag> AddSoftDeletionContext<TIdentifier, TEntity>(
        Action<SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>> contextConfigurator
    )
    where TEntity : IEntityWithSoftDelete<TEntity>
    {
        var definition = new SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> {
            Features = [],
        };

        contextConfigurator.Invoke(definition);
        builder.Definition.Contents.Add(definition);

        return builder;
    }

    public ModuleBuilder<TTag> AddHardDeletionContext<TIdentifier, TEntity>(
        Action<HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>> contextConfigurator
    )
    {
        if (typeof(TEntity).IsAssignableTo(typeof(IEntityWithSoftDelete<TEntity>)))
            throw new InvalidOperationException(
                $"Cannot add {nameof(AddHardDeletionContext)} to {typeof(TEntity).Name}. Use {nameof(AddSoftDeletionContext)} instead."
            );

        var definition = new HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> {
            Features = [],
        };

        contextConfigurator.Invoke(definition);
        builder.Definition.Contents.Add(definition);

        return builder;
    }
}


public static class DatabaseModuleBuilderExtensions
{
    extension<TTag>(ModuleBuilder<TTag> builder)
    {
        public DatabaseModuleDefinitionBuilder<TTag> DatabaseContext => new DatabaseModuleDefinitionBuilder<TTag>(builder);
    }
}
