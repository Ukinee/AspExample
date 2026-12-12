using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Synchronization.Dsl;

public interface IServerAsSynchronizationSot : IExtensionNode;
public interface IServerSynchronizationSotConsumer : IExtensionNode;
public interface IServerClientSyncNotificationSource : IExtensionNode;

public class ServerSynchronizationSot(DeclarationContext declarationContext) : IServerAsSynchronizationSot
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;

    public string ToStructuredString(TraversalContext context)
    {
        using (context.IndentationScope())
        {
            return $"{context.Indentation}Marker type for {nameof(IServerAsSynchronizationSot)}";
        }
    }
}

public class ServerSynchronizationSotConsumer(DeclarationContext declarationContext) : IServerSynchronizationSotConsumer
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;

    public string ToStructuredString(TraversalContext context)
    {
        using (context.IndentationScope())
        {
            return $"{context.Indentation}Marker type for {nameof(IServerSynchronizationSotConsumer)}";
        }
    }
}

public class ServerClientSyncNotificationSource(DeclarationContext declarationContext) : IServerClientSyncNotificationSource
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;

    public string ToStructuredString(TraversalContext context)
    {
        using (context.IndentationScope())
        {
            return $"{context.Indentation}Marker type for {nameof(IServerClientSyncNotificationSource)}";
        }
    }
}
