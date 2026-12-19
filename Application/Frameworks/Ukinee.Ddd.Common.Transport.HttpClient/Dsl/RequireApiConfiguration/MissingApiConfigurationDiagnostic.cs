using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl.RequireApiConfiguration;

public class MissingApiConfigurationDiagnostic(
    IModuleDefinitionNode moduleDefinition,
    IReadOnlyCollection<DeclarationContext> requiringApiDeclarationContexts
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source { get; } = moduleDefinition;
    public string Code => DslConstants.Core.Transport.Diagnostics.MissingApiConfigurationDiagnostic;

    public string Format()
    {
        var contexts = DescriberHelper.DeclarationsToString(
            requiringApiDeclarationContexts,
            Environment.NewLine,
            DescriberHelper.Indentation
        );

        var moduleName = DescriberHelper.TypeName(moduleDefinition.GetType());

        return $"There are several nodes requiring {nameof(ApiDatasourceDefinition)} in {nameof(IModuleDefinitionNode.Extensions)} of {moduleName}. "
               + $"Make sure you configured {nameof(RemoteDatasourceModuleBuilderExtensions.get_ApiDatasource)} on it."
               + $"{Environment.NewLine}Requiring nodes declared at:{Environment.NewLine}{contexts}";
    }
}
