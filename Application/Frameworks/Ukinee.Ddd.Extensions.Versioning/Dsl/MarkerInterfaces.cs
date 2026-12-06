using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Extensions.Versioning.Dsl;

public interface ISynchronizationSotNode : IExtensionNode;
public interface ISynchronizationSotConsumerNode : IExtensionNode;
public interface IClientSyncNotificationSourceNode : IExtensionNode;

public class SynchronizationSotNode(DeclarationPlace declarationPlace) : ISynchronizationSotNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}

public class SynchronizationSotConsumerNode(DeclarationPlace declarationPlace) : ISynchronizationSotConsumerNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}

public class ClientSyncNotificationSourceNode(DeclarationPlace declarationPlace) : IClientSyncNotificationSourceNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}
