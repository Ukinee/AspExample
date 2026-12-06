using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Dsl.Diagnostics;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public class SingleSourceOfTruthRegisterer(
    IEntityDefinitionNode definitionNode,
    DeclarationPlace declarationPlace
) : IExtensionNode, ISourceOfTruthRegistererNode, IValidatorNode, IOverridableNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        var sourceOfTruth = definitionNode.Modules.Single();

        sourceOfTruth.EditAggregate.Register(serviceCollection, policy);
        sourceOfTruth.ReadAggregate.Register(serviceCollection, policy);
    }

    public void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        switch (definitionNode.Modules.Count)
        {
            case 0: sink.Report(new NoSourceOfTruthRegistered<SingleSourceOfTruthRegisterer>(this)); break;
            case > 1: sink.Report(new MultipleSourcesOfTruthAreNotSupported<SingleSourceOfTruthRegisterer>(this, definitionNode.Modules)); break;
        }
    }
}
