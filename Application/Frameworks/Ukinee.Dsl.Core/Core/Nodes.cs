namespace Ukinee.Ddd.DependencyInjection.Core;

public interface IDslNode
{
    public DeclarationPlace DeclarationPlace { get; }

    public IDslNode? Parent { get; internal set; }
    public IReadOnlyList<IDslNode> Nodes { get; }

    public void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy);
}

public abstract class DslNode<TChild>(DeclarationPlace declarationPlace) : IDslNode
where TChild : IDslNode
{
    protected readonly List<TChild> Children = [];

    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
    public IDslNode? Parent { get; set; }
    public IReadOnlyList<IDslNode> Nodes => Children.Cast<IDslNode>().ToList();

    public void AddChild(TChild child)
    {
        if (child.Parent is not null)
            throw new InvalidOperationException($"Node {child.DeclarationPlace} already has a parent {child.Parent.DeclarationPlace}.");

        Children.Add(child);
        child.Parent = this;
    }

    public virtual void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy) { }
}

public abstract class EmptyDslNode(DeclarationPlace declarationPlace) : IDslNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
    public IReadOnlyList<IDslNode> Nodes { get; } = [];
    public IDslNode? Parent { get; set; }

    public virtual void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy) { }
}
