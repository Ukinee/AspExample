using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Synchronization.Dsl;

public interface IServerAsSynchronizationSot : IExtensionNode;
public interface IServerSynchronizationSotConsumer : IExtensionNode;
public interface IServerClientSyncNotificationSource : IExtensionNode;

public class ServerSynchronizationSot(DeclarationPlace declarationPlace) : IServerAsSynchronizationSot
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}

public class ServerSynchronizationSotConsumer(DeclarationPlace declarationPlace) : IServerSynchronizationSotConsumer
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}

public class ServerClientSyncNotificationSource(DeclarationPlace declarationPlace) : IServerClientSyncNotificationSource
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}
