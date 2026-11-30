using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.DependencyInjection.Core;

public interface IDslNode
{
    public DeclarationPlace DeclarationPlace { get; }

    public IDslNode? Parent { get; }
    public IReadOnlyList<IDslNode> Nodes { get; }

    public void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy);
    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy);
}

public abstract class DslNode : IDslNode
{
    protected DslNode(DeclarationPlace declarationPlace)
    {
        DeclarationPlace = declarationPlace;
    }

    public DeclarationPlace DeclarationPlace { get; }

    public IDslNode? Parent { get; internal set; }
    public abstract IReadOnlyList<IDslNode> Nodes { get; }

    public virtual void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy) { }

    public abstract void Register(IServiceCollection serviceCollection, RegistrationPolicy policy);
}

public abstract class DslNode<TChild>(DeclarationPlace declarationPlace) : DslNode(declarationPlace)
where TChild : DslNode
{
    private readonly List<TChild> _children = [];

    public IReadOnlyList<TChild> Children => _children;
    public override IReadOnlyList<IDslNode> Nodes => _children.Cast<IDslNode>().ToList(); // todo : fix to non alloc

    public void Add(TChild child)
    {
        if (child.Parent is not null)
            throw new InvalidOperationException($"Node {child.DeclarationPlace} already has a parent {child.Parent.DeclarationPlace}.");

        _children.Add(child);
        child.Parent = this;
    }

    public bool Remove(TChild child)
    {
        if (child.Parent == this)
            child.Parent = null;

        return _children.Remove(child);
    }

    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        foreach (var node in Children)
        {
            node.Register(serviceCollection, policy);
        }
    }

    public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        foreach (var node in Children)
        {
            node.Validate(sink, registrationPolicy);
        }
    }
}

public abstract class EmptyDslNode(DeclarationPlace declarationPlace) : DslNode(declarationPlace)
{
    public override IReadOnlyList<IDslNode> Nodes { get; } = [];
}
