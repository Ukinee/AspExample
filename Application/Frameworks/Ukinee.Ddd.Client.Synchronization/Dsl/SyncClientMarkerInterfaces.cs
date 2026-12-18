using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Visitors;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public interface IClientSynchronizationNotificationSource : IExtensionNode;

public class ClientSynchronizationNotificationSource(DeclarationContext declarationContext) : IClientSynchronizationNotificationSource
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        using (visitor.IndentationScope())
        {
            visitor.Builder.AppendLine($"{visitor.Indentation}Marker type for {nameof(IClientSynchronizationNotificationSource)}");
        }
    }
}
