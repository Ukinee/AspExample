using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Dsl.Diagnostics;

public class MultipleSourcesOfTruthAreNotSupported<T>(T source, List<IEntityModuleNode> modules) : IDiagnostic
where T : IExtensionNode
{
    public List<IEntityModuleNode> Modules { get; } = modules;
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => source;
    public string Code => SotDiagnosticCodes.MultipleSourcesOfTruthAreNotSupported;

    public string Format()
    {
        throw new NotImplementedException();
    }
}

public class NoSourceOfTruthRegistered<T>(T source) : IDiagnostic
where T : IExtensionNode

{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source => source;
    public string Code => SotDiagnosticCodes.NoSourceOfTruthRegistered;

    public string Format()
    {
        throw new NotImplementedException();
    }
}
