using System.Text;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public interface IDatabaseStorageModuleNode : IStorageModuleNode;
    public interface IInMemoryStorageModuleNode : IStorageModuleNode;

    public abstract class LocalEntityModule<TTag, TIdentifier, TEntity> : IStorageModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        protected LocalEntityModule(
            DeclarationContext declarationContext,
            EntityDefinition<TTag, TIdentifier, TEntity> parent
        )
        {
            DeclarationContext = declarationContext;
            Parent = parent;
            ReadServiceFeatureAggregate = new ServiceFeatureAggregateNode(declarationContext, this);
            EditServiceFeatureAggregate = new ServiceFeatureAggregateNode(declarationContext, this);
        }

        public DeclarationContext DeclarationContext { get; }
        public IEntityDefinitionNode Parent { get; }
        public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.EntityModule;

        public List<IFeatureNode> FeatureNodes { get; } = [];
        public List<IExtensionNode> Extensions { get; } = [];

        public ServiceFeatureAggregateNode ReadServiceFeatureAggregate { get; }
        public ServiceFeatureAggregateNode EditServiceFeatureAggregate { get; }

        public void Accept(DslDiagnosticVisitor visitor)
        {
            visitor.Visit(FeatureNodes);
            visitor.Visit(Extensions);
        }

        public void Accept(DslDebugViewVisitor visitor)
        {
            visitor.AddHeader(this);

            using (visitor.IndentationScope())
            {
                visitor.AddEnumeration("Features", FeatureNodes, false);
                visitor.AddEnumeration("Extensions", Extensions, false);
            }
        }

        public IEnumerable<INode> Traverse()
        {
            yield return this;

            foreach (var featureNode in FeatureNodes)
            foreach (var node in featureNode.Traverse())
                yield return node;

            foreach (var extensionNode in Extensions)
                yield return extensionNode;
        }
    }

    public class InMemoryEntityModule<TTag, TIdentifier, TEntity>(
        DeclarationContext declarationContext,
        EntityDefinition<TTag, TIdentifier, TEntity> parent
    ) : LocalEntityModule<TTag, TIdentifier, TEntity>(declarationContext, parent), IInMemoryStorageModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>(
        DeclarationContext declarationContext,
        EntityDefinition<TTag, TIdentifier, TEntity> parent
    ) : LocalEntityModule<TTag, TIdentifier, TEntity>(declarationContext, parent), IDatabaseStorageModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>(
        DeclarationContext declarationContext,
        EntityDefinition<TTag, TIdentifier, TEntity> parent
    ) : LocalEntityModule<TTag, TIdentifier, TEntity>(declarationContext, parent), IDatabaseStorageModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;
}
