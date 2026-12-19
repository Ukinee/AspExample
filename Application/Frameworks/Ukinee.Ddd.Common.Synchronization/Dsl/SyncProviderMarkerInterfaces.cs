using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Ddd.Common.Synchronization.Dsl;

public interface IServerSynchronizationSotConsumer : IExtensionNode
{
    public IDeclared Consumer { get; }
}

public interface IServerClientSyncNotificationSource : IExtensionNode;

public class ServerSynchronizationSotConsumer(DeclarationContext declarationContext, IDeclared consumer) : IServerSynchronizationSotConsumer
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public IDeclared Consumer { get; } = consumer;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        using (visitor.IndentationScope())
        {
            visitor.Builder.AppendLine($"{visitor.Indentation}Marker type for {nameof(IServerSynchronizationSotConsumer)}");
        }
    }
}

public class ServerClientSyncNotificationSource(DeclarationContext declarationContext) : IServerClientSyncNotificationSource
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        using (visitor.IndentationScope())
        {
            visitor.Builder.AppendLine($"{visitor.Indentation}Marker type for {nameof(IServerClientSyncNotificationSource)}");
        }
    }
}
