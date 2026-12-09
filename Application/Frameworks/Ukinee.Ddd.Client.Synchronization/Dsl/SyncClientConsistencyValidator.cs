using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public static class SyncSotHelper
{
    public static void AddIfNotExists<TEntity>(IEntityDefinitionNode entityDefinitionNode, DeclarationPlace declarationPlace)
    {
        if (entityDefinitionNode.Extensions.OfType<SynchronizationSotRegisterer<TEntity>>().Any())
            return;

        var overridableNode = entityDefinitionNode
            .Extensions
            .OfType<IOverridableNode>()
            .OfType<ISourceOfTruthRegistererNode>()
            .Cast<IExtensionNode>()
            .FirstOrDefault();

        if (overridableNode == null)
            throw new DslException(declarationPlace, $"Overridable {nameof(ISourceOfTruthRegistererNode)} don't exist in {nameof(entityDefinitionNode)}");

        entityDefinitionNode.Extensions.Remove(overridableNode);

        var registerer = new SynchronizationSotRegisterer<TEntity>(entityDefinitionNode, declarationPlace);
        entityDefinitionNode.Extensions.Add(registerer);
    }
}
