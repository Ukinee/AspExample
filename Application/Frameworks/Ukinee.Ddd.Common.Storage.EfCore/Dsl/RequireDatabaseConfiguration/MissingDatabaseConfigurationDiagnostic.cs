using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl.RequireDatabaseConfiguration;

public class MissingDatabaseConfigurationDiagnostic(
    IModuleDefinitionNode moduleDefinition,
    IReadOnlyCollection<DeclarationContext> contextsRequiringDatabase
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source { get; } = moduleDefinition;
    public string Code { get; }

    public string Format()
    {
        throw new NotImplementedException();
    }
}
