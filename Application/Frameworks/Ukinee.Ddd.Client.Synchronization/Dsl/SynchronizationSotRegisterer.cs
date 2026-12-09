using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public class SynchronizationSotRegisterer<TEntity>(
    IEntityDefinitionNode definitionNode,
    DeclarationPlace declarationPlace
) : IExtensionNode,
    ISourceOfTruthRegistererNode,
    IValidatorNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        var editSourceOfTruth = definitionNode.Modules.OfType<ITransportModuleNode>().Single();
        var readSourceOfTruth = definitionNode.Modules.OfType<IStorageModuleNode>().Single();

        editSourceOfTruth.EditAggregate.Register(serviceCollection, policy);
        readSourceOfTruth.ReadAggregate.Register(serviceCollection, policy);
    }

    public void Validate(IDiagnosticSink sink, RegistrationPolicy policy)
    {
        var transport = definitionNode.Modules.OfType<ITransportModuleNode>();
        var storage = definitionNode.Modules.OfType<IStorageModuleNode>();

        if (transport.Count() != 1 || storage.Count() != 1)
            throw new NotImplementedException();

        var store = definitionNode.Traverse().OfType<IClientSynchronizationStore>().FirstOrDefault();
        var notificationSource = definitionNode.Traverse().OfType<IClientSynchronizationNotificationSource>().FirstOrDefault();
        var executor = definitionNode.Traverse().OfType<IClientSynchronizationExecutor>().FirstOrDefault();

        if (store == null && notificationSource == null && executor == null)
            throw new NotImplementedException(1.ToString());

        if (store != null && notificationSource == null && executor != null)
            throw new NotImplementedException(2.ToString());

        if (executor == null)
            throw new NotImplementedException(3.ToString());

        if (store == null)
            throw new NotImplementedException(4.ToString());
    }
}
