using System;
using System.Collections.Generic;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core.Core;

// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public class ApiTransportEntityModule<TTag, TIdentifier, TEntity>(
        EntityDefinition<TTag, TIdentifier, TEntity> parent,
        DeclarationPlace declarationPlace
    ) : ITransportModuleNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
        public IEntityDefinitionNode Parent { get; } = parent;

        public List<IExtensionNode> Extensions { get; } = [];
        public List<IFeatureNode> Features { get; } = [];
        public List<IValidatorNode> CrossFeatureValidators { get; } = [];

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
}
