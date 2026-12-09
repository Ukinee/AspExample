using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core.Core;

// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public interface IDatabaseStorageModuleNode : IStorageModuleNode;
    public interface IInMemoryStorageModuleNode : IStorageModuleNode;

    public class LocalStorageEntityModule<TTag, TIdentifier, TEntity>(
        DeclarationPlace declarationPlace,
        EntityDefinition<TTag, TIdentifier, TEntity> parent
    ) : IStorageModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
        public IEntityDefinitionNode Parent { get; } = parent;

        public List<IFeatureNode> Features { get; } = [];
        public List<IValidatorNode> CrossFeatureValidators { get; } = [];
        public List<IExtensionNode> Extensions { get; } = [];

        public SourceOfTruthAggregate ReadAggregate { get; } = new SourceOfTruthAggregate();
        public SourceOfTruthAggregate EditAggregate { get; } = new SourceOfTruthAggregate();

        public IEnumerable<INode> Traverse()
        {
            foreach (var featureNode in Features)
            {
                yield return featureNode;
                
                foreach (var node in featureNode.Traverse())
                    yield return node;
            }

            foreach (var extensionNode in Extensions)
                yield return extensionNode;

            foreach (var validatorNode in CrossFeatureValidators)
                yield return validatorNode;
        }
    }

    public class InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>(
        DeclarationPlace declarationPlace,
        EntityDefinition<TTag, TIdentifier, TEntity> parent
    ) : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace, parent), IInMemoryStorageModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>(
        DeclarationPlace declarationPlace,
        EntityDefinition<TTag, TIdentifier, TEntity> parent
    ) : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace, parent), IDatabaseStorageModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>(
        DeclarationPlace declarationPlace,
        EntityDefinition<TTag, TIdentifier, TEntity> parent
    ) : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace, parent), IDatabaseStorageModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;
}
