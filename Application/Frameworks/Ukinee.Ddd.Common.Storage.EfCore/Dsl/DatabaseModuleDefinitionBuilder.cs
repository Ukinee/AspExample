using System.Diagnostics;
using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl.RequireDatabaseConfiguration;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl;

public static class DatabaseModuleBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity>(EntityDefinition<TTag, TIdentifier, TEntity> entityDefinition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public EntityDefinition<TTag, TIdentifier, TEntity> HardDeletionDatabaseStorageContext(
            Action<HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> contextConfigurator,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string? methodName = null
        )
        {
            Debug.Assert(nameof(HardDeletionDatabaseStorageContext) == DslConstants.Core.Storage.HardDeletionDatabaseStorageContext);
            methodName ??= nameof(HardDeletionDatabaseStorageContext);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Core.Storage.Database.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var root = entityDefinition.Parent;
            RequireDatabaseValidatorNode<TTag>.TryAdd(root, declarationContext);

            if (typeof(TEntity).IsAssignableTo(typeof(IEntityWithSoftDelete<TEntity>)))
                throw new DslException(
                    declarationContext,
                    $"Cannot add {nameof(HardDeletionDatabaseStorageContext)} to {typeof(TEntity).Name} because it's implementing {nameof(IEntityWithSoftDelete<>)}. Use {nameof(SoftDeletionDatabaseStorageContext)} instead."
                );

            var definition = new HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>(declarationContext, entityDefinition);
            entityDefinition.Modules.Add(definition);

            contextConfigurator.Invoke(definition);

            return entityDefinition;
        }
    }

    extension<TTag, TIdentifier, TEntity>(EntityDefinition<TTag, TIdentifier, TEntity> entityDefinition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public EntityDefinition<TTag, TIdentifier, TEntity> SoftDeletionDatabaseStorageContext(
            Action<SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> contextConfigurator,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string? methodName = null
        )
        {
            Debug.Assert(nameof(SoftDeletionDatabaseStorageContext) == DslConstants.Core.Storage.SoftDeletionDatabaseStorageContext);
            methodName ??= nameof(SoftDeletionDatabaseStorageContext);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Core.Storage.Database.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var root = entityDefinition.Parent;
            RequireDatabaseValidatorNode<TTag>.TryAdd(root, declarationContext);

            var definition = new SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>(declarationContext, entityDefinition);
            entityDefinition.Modules.Add(definition);

            contextConfigurator.Invoke(definition);

            return entityDefinition;
        }
    }
}
