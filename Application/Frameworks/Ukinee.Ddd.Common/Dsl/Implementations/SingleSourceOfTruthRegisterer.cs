using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Dsl.Diagnostics;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public class SingleSourceOfTruthRegisterer(DeclarationPlace declarationPlace) : EmptyDslNode(declarationPlace), ISourceOfTruthRegistererNode, IOverridableNode
{
    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        var sourceOfTruth = Parent!.Nodes.OfType<IDddSourceOfTruth>().Single();

        sourceOfTruth.EditAggregate.Register(serviceCollection, policy);
        sourceOfTruth.ReadAggregate.Register(serviceCollection, policy);
    }

    public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        var sourcesOfTruth = Parent!.Nodes.OfType<IDddSourceOfTruth>().ToList();

        switch (sourcesOfTruth.Count)
        {
            case 0: sink.Report(new NoSourceOfTruthRegistered<SingleSourceOfTruthRegisterer>(this)); break;
            case > 1: sink.Report(new MultipleSourcesOfTruthAreNotSupported<SingleSourceOfTruthRegisterer>(this, sourcesOfTruth)); break;
        }
    }
}
