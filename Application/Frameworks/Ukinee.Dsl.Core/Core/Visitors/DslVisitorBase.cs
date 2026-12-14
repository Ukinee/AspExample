using System.Text;

namespace Ukinee.Dsl.Core.Core.Visitors;

[Flags]
public enum NodeTypes
{
    Module = 1 << 0,
    EntityDefinition = 1 << 1,
    EntityModule = 1 << 2,
    EntityModuleFeature = 1 << 3,
    EntityModuleFeatureServices = 1 << 4,
    Extension = 1 << 5,
    Registerer = 1 << 6,

    All = Module | EntityDefinition | EntityModule | EntityModuleFeature | EntityModuleFeatureServices | Extension | Registerer,
}

public static class NodeTypeExtensions
{
    public static bool HasFlagFast(this NodeTypes value, NodeTypes flag)
    {
        return (value & flag) != 0;
    }
}


public abstract class DslVisitorBase(NodeTypes visitableNodeTypes)
{
    private readonly Stack<DeclarationContext> _stack = new Stack<DeclarationContext>();

    public NodeTypes VisitableNodeTypes { get; } = visitableNodeTypes;

    public int StackDepth => _stack.Count;

    public IReadOnlyCollection<DeclarationContext> DeclarationContexts => _stack;

    public void Visit(INode node)
    {
        if (!VisitableNodeTypes.HasFlagFast(node.NodeType))
            return;

        using (ContextScope(node.DeclarationContext))
            VisitInternal(node);
    }

    protected bool ShouldVisit(INode node)
    {
        return VisitableNodeTypes.HasFlagFast(node.NodeType);
    }

    protected bool ShouldVisit(IEnumerable<INode> nodes)
    {
        return nodes.Any(ShouldVisit);
    }

    public void Visit(IEnumerable<INode> nodes)
    {
        foreach (var node in nodes)
            Visit(node);
    }

    public IDisposable ContextScope(DeclarationContext context) =>
        new TraversalContextScope(this, context);

    public string GetTreePosition()
    {
        var declarationPlace = _stack.Peek().DeclarationPlace;

        if (_stack.Any(e => e.DeclarationPlace.FilePath != declarationPlace.FilePath))
            return string.Join(" | ", _stack.Reverse());

        var builder = new StringBuilder();

        var fileName = Path.GetFileName(declarationPlace.FilePath);

        builder.Append(fileName);
        builder.Append(' ');
        builder.AppendJoin(" -> ", _stack.Reverse().Select(e => e.ToShortString()));

        return builder.ToString();
    }

    protected abstract void VisitInternal(INode node);

    private class TraversalContextScope : IDisposable
    {
        private readonly DslVisitorBase _visitor;
        private bool _isDisposed;

        public TraversalContextScope(DslVisitorBase visitor, DeclarationContext scopeContext)
        {
            _visitor = visitor;
            visitor._stack.Push(scopeContext);
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _visitor._stack.Pop();
            _isDisposed = true;
        }
    }
}
