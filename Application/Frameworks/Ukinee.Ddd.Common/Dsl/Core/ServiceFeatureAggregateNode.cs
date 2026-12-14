using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.ServiceDefinitions;
using Ukinee.Dsl.Core.Core.Visitors;
using Ukinee.Dsl.Core.Utils;

namespace Ukinee.Ddd.Common.Dsl.Core;

public class ServiceFeatureAggregateNode : ServiceFeatureAggregate,
    IFeatureNode,
    IRegistererNode
{
    public ServiceFeatureAggregateNode(DeclarationContext declarationContext, IEntityModuleNode parent)
    {
        DeclarationContext = declarationContext;
        Parent = parent;
    }

    public IEntityModuleNode Parent { get; }
    public DeclarationContext DeclarationContext { get; }
    public NodeTypes NodeType => NodeTypes.EntityModuleFeature | NodeTypes.Registerer;

    public List<IExtensionNode> Extensions { get; } = [];

    public IEnumerable<Type> RegisteringInterfaces => Features
        .SelectMany(f => f.Services)
        .SelectMany(d => d.Interfaces)
        .Select(i => i.InterfaceType);

    public IEnumerable<INode> Traverse()
    {
        yield return this;

        foreach (var extensionNode in Extensions)
            yield return extensionNode;
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
        visitor.Visit(Features);
        visitor.Visit(Extensions);
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        using (visitor.IndentationScope())
        {
            visitor.AddEnumeration("Services Groups", Features, false);
            visitor.AddEnumeration("Extensions", Extensions, false);
        }
    }

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        foreach (var feature in Features)
        {
            var services = feature.Compile();

            PayloadHelper.AddFiltered(serviceCollection, policy, services.Select(x => x.ServiceDescriptor));
        }
    }
}
