using System.Text;
using Ukinee.Dsl.Core.Utils;

namespace Ukinee.Dsl.Core.Core;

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

[Flags]
public enum VisitorViewOptions
{
    NodeFeatureDescriptions = 1 << 0, // Search for IDeclarationDescriptor
    NodeRegisteredAtMetadata = 1 << 1, // DeclarationContext
    ServiceGenericArguments = 1 << 2,

    All = NodeFeatureDescriptions | NodeRegisteredAtMetadata | ServiceGenericArguments,
}

public static class VisitorViewOptionsExtensions
{
    public static bool HasFlagFast(this VisitorViewOptions value, VisitorViewOptions flag)
    {
        return (value & flag) != 0;
    }
}

public interface ITraversableNode
{
    public IEnumerable<INode> Traverse();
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

public class DslDiagnosticVisitor(
    IDiagnosticSink diagnosticSink,
    RegistrationPolicy policy,
    NodeTypes visitableNodeTypes
) : DslVisitorBase(visitableNodeTypes)
{
    public RegistrationPolicy Policy { get; } = policy;

    public void Report(IDiagnostic diagnostic)
    {
        diagnosticSink.Report(diagnostic);
    }

    protected override void VisitInternal(INode node)
    {
        node.Accept(this);
    }
}

public class DslDebugViewVisitor : DslVisitorBase
{
    private int _indentationScopes;

    public DslDebugViewVisitor(
        string singleIndentation,
        VisitorViewOptions visitorViewOptions,
        NodeTypes visitableNodeTypes
    ) : base(visitableNodeTypes)
    {
        SingleIndentation = singleIndentation;
        VisitorViewOptions = visitorViewOptions;
    }

    public VisitorViewOptions VisitorViewOptions { get; }

    public int IndentionCount => StackDepth + _indentationScopes - 1;

    public StringBuilder Builder { get; } = new StringBuilder();

    public string SingleIndentation { get; }
    public string Indentation => string.Concat(Enumerable.Repeat(SingleIndentation, IndentionCount));

    public IDisposable IndentationScope() =>
        new TraversalIndentationScope(this);

    public void AddHeader(INode node)
    {
        AddHeader(Indentation, TypeHelper.GetName(node.GetType()));
    }

    public void AddHeader(string indentation, string name)
    {
        Builder.Append(indentation);
        Builder.Append(name);

        if (!VisitorViewOptions.HasFlag(VisitorViewOptions.NodeRegisteredAtMetadata))
        {
            Builder.AppendLine();

            return;
        }

        Builder.Append(" registered at: ");
        Builder.AppendLine(GetTreePosition());
    }

    public void AddEnumeration(string header, IReadOnlyCollection<INode> nodes, bool indent)
    {
        if (nodes.Count == 0 || !ShouldVisit(nodes))
            return;

        var indentation = Indentation;

        Builder.Append(indentation);
        Builder.Append(header);
        Builder.AppendLine(":");

        if (!indent)
        {
            foreach (var node in nodes)
                Visit(node);

            return;
        }

        using (IndentationScope())
        {
            foreach (var node in nodes)
                Visit(node);
        }
    }

    protected override void VisitInternal(INode node) =>
        node.Accept(this);

    private class TraversalIndentationScope : IDisposable
    {
        private readonly DslDebugViewVisitor _visitor;
        private bool _isDisposed;

        public TraversalIndentationScope(DslDebugViewVisitor visitor)
        {
            _visitor = visitor;
            visitor._indentationScopes++;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _visitor._indentationScopes--;
            _isDisposed = true;
        }
    }
}
