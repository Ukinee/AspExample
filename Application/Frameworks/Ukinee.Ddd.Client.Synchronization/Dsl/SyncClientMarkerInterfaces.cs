using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public interface IClientSynchronizationStore : IExtensionNode;
public interface IClientSynchronizationNotificationSource : IExtensionNode;
public interface IClientSynchronizationExecutor : IExtensionNode;

public class ClientSynchronizationStore(DeclarationPlace declarationPlace) : IClientSynchronizationStore
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}

public class ClientSynchronizationNotificationSource(DeclarationPlace declarationPlace) : IClientSynchronizationNotificationSource
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}

public class ClientSynchronizationCatchUpService(DeclarationPlace declarationPlace) : IClientSynchronizationExecutor
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}
