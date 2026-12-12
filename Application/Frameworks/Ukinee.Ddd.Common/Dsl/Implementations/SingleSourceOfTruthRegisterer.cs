using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Dsl.Diagnostics;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public class SingleSourceOfTruthRegisterer(
    IEntityDefinitionNode definitionNode,
    DeclarationContext declarationContext
) : IExtensionNode, ISourceOfTruthRegistererNode, IOverridableNode
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        var sourceOfTruth = definitionNode.Modules.Single();

        sourceOfTruth.EditServiceFeatureAggregate.Register(serviceCollection, policy);
        sourceOfTruth.ReadServiceFeatureAggregate.Register(serviceCollection, policy);
    }

    public string ToStructuredString(TraversalContext context)
    {
        using (context.ContextScope(DeclarationContext))
        {
            var builder = new StringBuilder();
            var indentation = context.Indentation;

            context.AddHeader(this, builder);

            switch (definitionNode.Modules.Count)
            {
                case 0: context.Report(new NoSourceOfTruthRegistered<SingleSourceOfTruthRegisterer>(this)); break;
                case > 1: context.Report(new MultipleSourcesOfTruthAreNotSupported<SingleSourceOfTruthRegisterer>(this, definitionNode.Modules)); break;

                case 1:
                    builder.Append(indentation);
                    builder.Append(context.SingleIndentation);
                    builder.Append($"Using node {definitionNode.Modules.Single().GetType().Name} as source of truth");

                    break;
            }

            return builder.ToString();
        }
    }
}
