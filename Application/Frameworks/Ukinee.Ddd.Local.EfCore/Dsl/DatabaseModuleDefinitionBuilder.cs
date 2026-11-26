using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Local.EfCore.Dsl;

public class DatabaseModuleDefinitionBuilder<TTag>(ModuleBuilder<TTag> builder)
{
    public ModuleBuilder<TTag> AddSoftDeletionContext<TIdentifier, TEntity>(
        Action<SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> contextConfigurator
    )
    where TEntity : IEntityWithSoftDelete<TEntity>
    {
        var definition = new SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> {
            Features = [],
        };

        contextConfigurator.Invoke(definition);
        builder.Definition.EntityDefinitions.Add(definition);

        return builder;
    }

    public ModuleBuilder<TTag> AddHardDeletionContext<TIdentifier, TEntity>(
        Action<HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> contextConfigurator
    )
    {
        if (typeof(TEntity).IsAssignableTo(typeof(IEntityWithSoftDelete<TEntity>)))
            throw new InvalidOperationException(
                $"Cannot add {nameof(AddHardDeletionContext)} to {typeof(TEntity).Name}. Use {nameof(AddSoftDeletionContext)} instead."
            );

        var definition = new HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> {
            Features = [],
        };

        contextConfigurator.Invoke(definition);
        builder.Definition.EntityDefinitions.Add(definition);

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
