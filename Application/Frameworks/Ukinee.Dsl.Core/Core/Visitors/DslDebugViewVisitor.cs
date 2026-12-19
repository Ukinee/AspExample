using System.Text;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Utils;

namespace Ukinee.Dsl.Core.Visitors;

[Flags]
public enum VisitorViewOptions
{
    NodeFeatureDescriptions = 1 << 0,
    NodeRegisteredAtMetadata = 1 << 1,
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

public class DslDebugViewVisitor : DslVisitorBase
{
    private int _indentationScopes;

    public DslDebugViewVisitor(
        string singleIndentation,
        VisitorViewOptions visitorViewOptions,
        VisitorNodeTypes visitableVisitorNodeTypes
    ) : base(visitableVisitorNodeTypes)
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
        AddHeader(Indentation, DescriberHelper.TypeName(node.GetType()));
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
