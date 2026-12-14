using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl.Diagnostics;

public class MissingDatabaseVersioningDiagnostics(IModuleDefinitionNode moduleDefinitionNode, IReadOnlyCollection<DeclarationContext> contexts) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => moduleDefinitionNode;
    public string Code { get; }

    public string Format()
    {
        throw new NotImplementedException();
    }
}
