using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Diagnostics;

public class MultipleSourcesOfTruthAreNotSupported<T>(T source, List<IEntityModuleNode> modules) : IDiagnostic
where T : IValidatorNode
{
    public List<IEntityModuleNode> Modules { get; } = modules;
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public object Source => source;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class NoSourceOfTruthRegistered<T>(T source) : IDiagnostic
where T : IValidatorNode
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public object Source => source;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}
