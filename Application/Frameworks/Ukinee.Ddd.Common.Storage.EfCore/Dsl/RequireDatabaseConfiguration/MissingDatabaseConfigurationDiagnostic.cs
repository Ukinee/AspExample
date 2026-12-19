using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl.RequireDatabaseConfiguration;

public class MissingDatabaseConfigurationDiagnostic(
    IModuleDefinitionNode moduleDefinition,
    IReadOnlyCollection<DeclarationContext> contextsRequiringDatabase
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source { get; } = moduleDefinition;
    public string Code => DslConstants.Core.Storage.Ddd.Diagnostics.MissingDatabaseConfigurationDiagnostic;

    public string Format()
    {
        var contexts = DescriberHelper.DeclarationsToString(
            contextsRequiringDatabase,
            Environment.NewLine,
            DescriberHelper.Indentation
        );

        var moduleName = DescriberHelper.TypeName(moduleDefinition.GetType());

        return $"There are several nodes requiring {nameof(TaggedDbContext<>)} registered somewhere in {moduleName}. "
               + $"Make sure you configured {nameof(DatabaseDatasourceModuleBuilderExtensions.get_DatabaseDatasource)} on it."
               + $"{Environment.NewLine}Requiring nodes declared at:{Environment.NewLine}{contexts}";
    }
}
