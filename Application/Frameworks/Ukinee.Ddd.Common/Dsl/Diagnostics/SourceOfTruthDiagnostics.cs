using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Dsl.Implementations;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Diagnostics;

public class MultipleSourcesOfTruthAreNotSupported<T>(T node, List<IDddSourceOfTruth> sourcesOfTruth) : IDiagnostic
where T : IDslNode, ISourceOfTruthRegistererNode
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public IDslNode Node => node;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class NoSourceOfTruthRegistered<T>(T node) : IDiagnostic
where T : IDslNode, ISourceOfTruthRegistererNode
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public IDslNode Node => node;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}
