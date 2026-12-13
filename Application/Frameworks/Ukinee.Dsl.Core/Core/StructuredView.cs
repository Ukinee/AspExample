using System.Text;

namespace Ukinee.Dsl.Core.Core;

[Flags]
public enum StructuredViewOptions
{
    Structure = 1 << 0, // Tree
    StructuredServices = 1 << 1, // Services + Endpoints

    Diagnostics = 1 << 2, // Diagnostics
    FeaturesDescriptions = 1 << 3, // Search for IDeclarationDescriptor
    Metadata = 1 << 4, // DeclarationContext

    Summary = Structure | Diagnostics | FeaturesDescriptions,
    All = Structure | StructuredServices | Diagnostics | FeaturesDescriptions | Metadata,
}

public static class StructuredViewOptionsExtensions
{
    public static bool HasFlagFast(this StructuredViewOptions value, StructuredViewOptions flag)
    {
        return (value & flag) != 0;
    }
}

public interface ITraversableNode
{
    public IEnumerable<INode> Traverse();
}

public class TraversalContext
{
    private readonly Stack<DeclarationContext> _stack = new Stack<DeclarationContext>();
    private readonly IStructuredSink _structuredSink;
    private int _indentationScopes;

    public TraversalContext(
        IStructuredSink structuredSink,
        StructuredViewOptions structuredViewOptions,
        RegistrationPolicy policy,
        string singleIndentation
    )
    {
        SingleIndentation = singleIndentation;
        StructuredViewOptions = structuredViewOptions;
        Policy = policy;
        _structuredSink = structuredSink;
    }

    public StructuredViewOptions StructuredViewOptions { get; }
    public RegistrationPolicy Policy { get; }
    public IReadOnlyCollection<DeclarationContext> DeclarationContexts => _stack;

    public int IndentionCount => _stack.Count + _indentationScopes - 1;
    public string SingleIndentation { get; }
    public string Indentation => string.Concat(Enumerable.Repeat(SingleIndentation, IndentionCount));
    public string TreePosition => string.Join(" | ", _stack);

    public IDisposable ContextScope(DeclarationContext context) =>
        new TraversalContextScope(this, context);

    public IDisposable IndentationScope() =>
        new TraversalIndentationScope(this);

    public void Report(IDiagnostic diagnostic) =>
        _structuredSink.Report(Indentation, diagnostic);

    public void Show(IStructuredView view) =>
        _structuredSink.Show(Indentation, view);

    public string DescribeNodeDebug(INode node)
    {
        var builder = new StringBuilder();

        AddHeader(Indentation, node, builder);

        return builder.ToString();
    }

    public void AddHeader(INode node, StringBuilder builder)
    {
        AddHeader(Indentation, node, builder);
    }

    public void AddHeader(string indentation, INode node, StringBuilder builder)
    {
        if (StructuredViewOptions.HasFlag(StructuredViewOptions.Metadata))
        {
            builder.Append(indentation);
            builder.AppendLine(node.DeclarationContext.ToString());

            builder.Append(indentation);
            builder.AppendLine(TreePosition);
        }

        builder.Append(indentation);
        builder.AppendLine(node.GetType().Name);
    }

    public void AddEnumeration(string header, IReadOnlyCollection<INode> nodes, StringBuilder builder, bool indent)
    {
        if(nodes.Count == 0)
            return;
        
        var indentation = Indentation;

        builder.Append(indentation);
        builder.Append(header);
        builder.AppendLine(":");

        if (!indent)
        {
            foreach (var node in nodes)
                builder.AppendLine(node.ToStructuredString(this));

            return;
        }

        using (IndentationScope())
        {
            foreach (var node in nodes)
                builder.AppendLine(node.ToStructuredString(this));
        }
    }

    private class TraversalContextScope : IDisposable
    {
        private readonly TraversalContext _context;
        private bool _isDisposed;

        public TraversalContextScope(TraversalContext context, DeclarationContext scopeContext)
        {
            _context = context;
            context._stack.Push(scopeContext);
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _context._stack.Pop();
            _isDisposed = true;
        }
    }

    private class TraversalIndentationScope : IDisposable
    {
        private readonly TraversalContext _context;
        private bool _isDisposed;

        public TraversalIndentationScope(TraversalContext context)
        {
            _context = context;
            context._indentationScopes++;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _context._indentationScopes--;
            _isDisposed = true;
        }
    }
}
