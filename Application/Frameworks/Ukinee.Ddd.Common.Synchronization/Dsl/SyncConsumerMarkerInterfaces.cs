using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Synchronization.Dsl;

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

public class ClientSynchronizationExecutor(DeclarationPlace declarationPlace) : IClientSynchronizationExecutor
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
}
