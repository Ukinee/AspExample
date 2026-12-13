using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.Synchronization.Dsl.Diagnostics;
using Ukinee.Ddd.Client.Synchronization.Dsl.Dicagnostics;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public class SynchronizationSotRegisterer<TEntity>(
    IEntityDefinitionNode definitionNode,
    DeclarationContext declarationContext
) : IExtensionNode,
    ISourceOfTruthRegistererNode
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension | NodeTypes.Registerer;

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

        var store = definitionNode.Traverse().OfType<IClientSynchronizationStore>().FirstOrDefault();
        var notificationSource = definitionNode.Traverse().OfType<IClientSynchronizationNotificationSource>().FirstOrDefault();
        var executor = definitionNode.Traverse().OfType<IClientSynchronizationExecutor>().FirstOrDefault();

        if (store == null && notificationSource == null && executor == null)
        {
            visitor.Report(new SynchronizationDeclaredWithoutItsModulesDiagnostic(DeclarationContext, definitionNode));

            return;
        }

        if (store != null && notificationSource == null && executor != null)
        {
            visitor.Report(new SynchronizationDeclaredWithoutNotificationSourceDiagnostic(DeclarationContext, definitionNode, store, executor));

            return;
        }

        if (executor == null)
            visitor.Report(new SynchronizationDeclaredWithoutExecutorDiagnostic(DeclarationContext, definitionNode));

        if (store == null)
            visitor.Report(new SynchronizationDeclaredWithoutStoreDiagnostic(DeclarationContext, definitionNode));
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);
    }
}
