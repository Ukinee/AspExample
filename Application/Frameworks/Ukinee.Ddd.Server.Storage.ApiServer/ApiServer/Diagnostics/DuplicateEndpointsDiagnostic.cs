using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Storage.ApiServer.Diagnostics;

public class DuplicateEndpointsDiagnostic<TTag, TIdentifier, TEntity>(
    ApiServerDefinition<TTag, TIdentifier, TEntity> definition,
    IReadOnlyCollection<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> duplicateEndpoints
) : IDiagnostic
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => definition;
    public string Code => DslConstants.Core.Storage.ApiServer.Diagnostics.DuplicateEndpointsDiagnostic;

    public string Format()
    {
        var indentation = DescriberHelper.Indentation;

        var descriptions = DescriberHelper.DeclaredToString(
            duplicateEndpoints,
            indentation,
            d => $"{d.EndpointType} {d.Key} {d.Pattern}"
        );

        var description = string.Join(Environment.NewLine, descriptions);

        return
            $"{nameof(ApiServerDefinition<,,>)} declared at {definition.DeclarationContext.ToShortString()} contains duplicate endpoints:{Environment.NewLine}{description}";
    }
}
