using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public static class SyncSotHelper
{
    public static void AddIfNotExists<TEntity>(IEntityDefinitionNode entityDefinitionNode, DeclarationContext declarationContext)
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
            throw new DslException(
                declarationContext,
                $"Overridable {nameof(ISourceOfTruthRegistererNode)} don't exist in {nameof(entityDefinitionNode)}. Make sure it is not overridden by other extensions"
            );

        entityDefinitionNode.Extensions.Remove(overridableNode);

        var registerer = new SynchronizationSotRegisterer<TEntity>(entityDefinitionNode, declarationContext);
        entityDefinitionNode.Extensions.Add(registerer);
    }
}
