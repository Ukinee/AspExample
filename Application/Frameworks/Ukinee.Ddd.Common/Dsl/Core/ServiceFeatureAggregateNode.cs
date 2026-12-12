using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Utils;

namespace Ukinee.Ddd.Common.Dsl.Core;

public class ServiceFeatureAggregateNode : ServiceFeatureAggregate, IFeatureNode, IRegistererNode
{
    public ServiceFeatureAggregateNode(DeclarationContext declarationContext, IEntityModuleNode parent)
    {
        DeclarationContext = declarationContext;
        Parent = parent;
    }

    public IEntityModuleNode Parent { get; }
    public DeclarationContext DeclarationContext { get; }
    public List<IExtensionNode> Extensions { get; } = [];

    public IEnumerable<INode> Traverse()
    {
        yield return this;

        foreach (var extensionNode in Extensions)
            yield return extensionNode;
    }

    public string ToStructuredString(TraversalContext context)
    {
        using (context.ContextScope(DeclarationContext))
        {
            var builder = new StringBuilder();

            context.AddHeader(this, builder);

            using (context.IndentationScope())
            {
                context.AddEnumeration(nameof(Features), Features, builder, true);
                context.AddEnumeration(nameof(Extensions), Extensions, builder, true);
            }

            return builder.ToString();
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
