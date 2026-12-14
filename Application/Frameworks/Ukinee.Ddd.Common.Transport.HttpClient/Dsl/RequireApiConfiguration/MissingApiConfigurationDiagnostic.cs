using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl.RequireApiConfiguration;

public class MissingApiConfigurationDiagnostic(
    IModuleDefinitionNode moduleDefinition,
    IReadOnlyCollection<DeclarationContext> requiringApiDeclarationContexts
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source { get; } = moduleDefinition;
    public string Code { get; }

    public string Format()
    {
        throw new NotImplementedException();
    }
}
