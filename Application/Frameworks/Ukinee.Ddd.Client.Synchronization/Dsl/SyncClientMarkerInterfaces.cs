using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public interface IClientSynchronizationStore : IExtensionNode;
public interface IClientSynchronizationNotificationSource : IExtensionNode;
public interface IClientSynchronizationExecutor : IExtensionNode;

public class ClientSynchronizationStore(DeclarationContext declarationContext) : IClientSynchronizationStore
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor) =>
        visitor.Builder.AppendLine($"{visitor.Indentation}Marker class for {nameof(IClientSynchronizationStore)}");
}

public class ClientSynchronizationNotificationSource(DeclarationContext declarationContext) : IClientSynchronizationNotificationSource
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor) =>
        visitor.Builder.AppendLine($"{visitor.Indentation}Marker class for {nameof(IClientSynchronizationNotificationSource)}");
}

public class ClientSynchronizationCatchUpService(DeclarationContext declarationContext) : IClientSynchronizationExecutor
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor) =>
        visitor.Builder.AppendLine($"{visitor.Indentation}Marker class for {nameof(IClientSynchronizationExecutor)}");
}
