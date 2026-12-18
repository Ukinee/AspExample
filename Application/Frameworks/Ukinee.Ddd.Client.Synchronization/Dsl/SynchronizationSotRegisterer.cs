using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Client.Synchronization.Dsl.Diagnostics;
using Ukinee.Ddd.Client.Synchronization.Dsl.Dicagnostics;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Visitors;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public class SynchronizationSotRegisterer<TEntity>(
    IEntityDefinitionNode definitionNode,
    DeclarationContext declarationContext
) : IExtensionNode,
    ISourceOfTruthRegistererNode
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension | VisitorNodeTypes.Registerer;

    public IEnumerable<Type> RegisteringTypes { get; } = [];

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        var editSourceOfTruth = definitionNode.Modules.OfType<ITransportModuleNode>().Single();
        var readSourceOfTruth = definitionNode.Modules.OfType<IStorageModuleNode>().Single();

        editSourceOfTruth.EditServiceFeatureAggregate.Register(serviceCollection, policy);
        readSourceOfTruth.ReadServiceFeatureAggregate.Register(serviceCollection, policy);
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
        var transport = definitionNode.Modules.OfType<ITransportModuleNode>().ToList();
        var storage = definitionNode.Modules.OfType<IStorageModuleNode>().ToList();

        if (transport.Count != 1 || storage.Count != 1)
            visitor.Report(new SynchronizationDeclaredWithInvalidStorageOrTransportCountDiagnostic(definitionNode, storage, transport));

        GetRegisteredInfo(out var hasSyncTarget, out var hasCatchUp, out var hasResync);

        bool hasExecutor = hasCatchUp && hasResync;

        var notificationSource = definitionNode.Traverse().OfType<IClientSynchronizationNotificationSource>().FirstOrDefault();

        if (!hasSyncTarget && notificationSource == null && !hasExecutor)
        {
            visitor.Report(new SynchronizationDeclaredWithoutItsModulesDiagnostic(DeclarationContext, definitionNode));

            return;
        }

        if (hasSyncTarget && notificationSource == null && hasExecutor)
        {
            visitor.Report(new SynchronizationDeclaredWithoutNotificationSourceDiagnostic(DeclarationContext, definitionNode));

            return;
        }

        if (hasExecutor == false)
            visitor.Report(new SynchronizationDeclaredWithoutExecutorDiagnostic(DeclarationContext, definitionNode));

        if (hasSyncTarget == false)
            visitor.Report(new SynchronizationDeclaredWithoutStoreDiagnostic(DeclarationContext, definitionNode));
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        if (!visitor.VisitorViewOptions.HasFlagFast(VisitorViewOptions.NodeFeatureDescriptions))
            return;

        var transport = definitionNode.Modules.OfType<ITransportModuleNode>().ToList();
        var storage = definitionNode.Modules.OfType<IStorageModuleNode>().ToList();

        var notificationSource = definitionNode.Traverse().OfType<IClientSynchronizationNotificationSource>().FirstOrDefault();

        GetRegisteredInfo(out var hasSyncTarget, out var hasCatchUp, out var hasResync);

        var builder = visitor.Builder;

        using (visitor.IndentationScope())
        {
            var indentation = visitor.Indentation;

            builder.AppendLine($"{indentation}TransportCount: {transport.Count}");
            builder.AppendLine($"{indentation}StorageCount: {storage.Count}");

            builder.AppendLine();

            builder.AppendLine($"{indentation}{SynchronizationConstants.Description}");
            builder.AppendLine($"{indentation}Status:");

            using (visitor.IndentationScope())
            {
                var nextIndentation = visitor.Indentation;

                builder.AppendLine($"{nextIndentation}{nameof(hasSyncTarget)}: {hasSyncTarget}");
                builder.AppendLine($"{nextIndentation}{nameof(hasCatchUp)}: {hasCatchUp}");
                builder.AppendLine($"{nextIndentation}{nameof(hasResync)}: {hasResync}");
                builder.AppendLine($"{nextIndentation}hasNotificationSource: {notificationSource != null}");
            }
        }
    }

    private void GetRegisteredInfo(out bool hasSyncTarget, out bool hasCatchUp, out bool hasResync)
    {
        var registerers = definitionNode.Traverse().OfType<IRegistererNode>().ToList();

        hasSyncTarget = registerers
            .SelectMany(r => r.RegisteringTypes)
            .Where(r => r.IsGenericType)
            .Any(iface => iface.GetGenericTypeDefinition() == typeof(ISyncTarget<,,>));

        hasCatchUp = registerers
            .SelectMany(r => r.RegisteringTypes)
            .Where(r => r.IsGenericType)
            .Any(iface => iface.GetGenericTypeDefinition() == typeof(ICatchUpService<,>));

        hasResync = registerers
            .SelectMany(r => r.RegisteringTypes)
            .Where(r => r.IsGenericType)
            .Any(iface => iface.GetGenericTypeDefinition() == typeof(IEntityResyncService<,,>));
    }

    public static void TryAdd(IEntityDefinitionNode entityDefinitionNode, DeclarationContext declarationContext)
    {
        if (entityDefinitionNode.Extensions.OfType<SynchronizationSotRegisterer<TEntity>>().Any())
            return;

        var overridableNode = entityDefinitionNode
            .Extensions
            .OfType<IOverridableNode>()
            .OfType<ISourceOfTruthRegistererNode>()
            .FirstOrDefault();

        if (overridableNode == null)
            throw new DslException(
                declarationContext,
                $"Overridable {nameof(ISourceOfTruthRegistererNode)} don't exist in {nameof(entityDefinitionNode)}. Make sure it is not overridden by other extensions"
            );

        entityDefinitionNode.Extensions.Remove((IExtensionNode)overridableNode);

        var registerer = new SynchronizationSotRegisterer<TEntity>(entityDefinitionNode, declarationContext);
        entityDefinitionNode.Extensions.Add(registerer);
    }
}
