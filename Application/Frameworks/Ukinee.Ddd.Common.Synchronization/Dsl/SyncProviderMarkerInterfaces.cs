using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Synchronization.Dsl;

public interface IServerAsSynchronizationSot : IExtensionNode;
public interface IServerSynchronizationSotConsumer : IExtensionNode;
public interface IServerClientSyncNotificationSource : IExtensionNode;

public class ServerSynchronizationSot(DeclarationContext declarationContext) : IServerAsSynchronizationSot
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.Builder.AppendLine($"{visitor.Indentation}Marker type for {nameof(IServerAsSynchronizationSot)}");
    }
}

public class ServerSynchronizationSotConsumer(DeclarationContext declarationContext) : IServerSynchronizationSotConsumer
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.Builder.AppendLine($"{visitor.Indentation}Marker type for {nameof(IServerSynchronizationSotConsumer)}");
    }
}

public class ServerClientSyncNotificationSource(DeclarationContext declarationContext) : IServerClientSyncNotificationSource
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.Builder.AppendLine($"{visitor.Indentation}Marker type for {nameof(IServerClientSyncNotificationSource)}");
    }
}
