using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Dsl.Diagnostics;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public class SingleSourceOfTruthRegisterer(
    IEntityDefinitionNode definitionNode,
    DeclarationContext declarationContext
) : IExtensionNode, ISourceOfTruthRegistererNode, IOverridableNode
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension | VisitorNodeTypes.Registerer;
    public IEnumerable<Type> RegisteringTypes { get; } = [];

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        var sourceOfTruth = definitionNode.Modules.Single();

        sourceOfTruth.EditServiceFeatureAggregate.Register(serviceCollection, policy);
        sourceOfTruth.ReadServiceFeatureAggregate.Register(serviceCollection, policy);
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
        switch (definitionNode.Modules.Count)
        {
            case 0: visitor.Report(new NoSourceOfTruthRegistered<SingleSourceOfTruthRegisterer>(definitionNode, this)); break;
            case > 1: visitor.Report(new MultipleSourcesOfTruthAreNotSupported<SingleSourceOfTruthRegisterer>(this, definitionNode)); break;
        }
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        // switch (definitionNode.Modules.Count)
        // {
        //     case 1:
        //         builder.Append(indentation);
        //         builder.Append(visitor.SingleIndentation);
        //         builder.Append($"Using node {definitionNode.Modules.Single().GetType().Name} as source of truth");
        //
        //         break;
        // }
    }
}
