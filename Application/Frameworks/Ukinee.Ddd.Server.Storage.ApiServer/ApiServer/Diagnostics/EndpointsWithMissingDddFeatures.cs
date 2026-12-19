using System.Text;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Storage.ApiServer.Diagnostics;

public class EndpointsWithMissingDddFeaturesDiagnostic<TTag, TIdentifier, TEntity>(
    DddDefinition<TIdentifier, TEntity> dddDefinition,
    ApiServerDefinition<TTag, TIdentifier, TEntity> apiServerDefinition,
    IReadOnlyCollection<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> endpointsWithMissingDddFeatures
) : IDiagnostic
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => apiServerDefinition;
    public string Code => DslConstants.Core.Storage.ApiServer.Diagnostics.EndpointsWithMissingDddFeatures;

    public string Format()
    {
        var builder = new StringBuilder();
        var indentation = DescriberHelper.Indentation;

        builder.AppendLine(
            $"Found {endpointsWithMissingDddFeatures.Count} endpoints with missing DDD features. Ddd declared at {dddDefinition.DeclarationContext.ToString()}:"
        );

        var description = DescriberHelper.DeclaredToString(
            endpointsWithMissingDddFeatures,
            indentation,
            d =>
            {
                var result = $"{d.Key}";

                if (!string.IsNullOrEmpty(d.DependencyRegistrationHint))
                    result += $": {d.DependencyRegistrationHint}";

                return result;
            }
        );

        builder.AppendLine(description);

        return builder.ToString();
    }
}
