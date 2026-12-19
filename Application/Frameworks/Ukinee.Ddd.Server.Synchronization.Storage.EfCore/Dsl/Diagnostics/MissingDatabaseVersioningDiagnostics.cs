using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl.ProviderSpecifics.Postgres;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl.Diagnostics;

public class MissingDatabaseVersioningDiagnostics(IModuleDefinitionNode moduleDefinition, IReadOnlyCollection<DeclarationContext> contexts) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => moduleDefinition;
    public string Code => DatabaseSyncDiagnosticCodes.MissingDatabaseVersioningDiagnostics;

    public string Format()
    {
        var contextsDescription = DescriberHelper.DeclarationsToString(
            contexts,
            Environment.NewLine,
            DescriberHelper.Indentation
        );

        return $"There are several nodes requiring {nameof(DatabaseDatasourceModuleBuilderExtensions.get_DatabaseDatasource)} to be configured as versioned."
               + $"Make sure you configured it with {nameof(VersioningDatabaseDataSourceFactoryExtensions)}.{nameof(VersioningDatabaseDataSourceFactoryExtensions.SetVersioningSourceOfTruth)} "
               + $"(or similar provider specific method like {nameof(PostgresDatabaseDatasourceModuleBuilderExtensions.RegisterPostgresVersioningSourceOfTruth)})."
               + $"{Environment.NewLine}Requiring nodes declared at:{Environment.NewLine}{contextsDescription}";
    }
}
