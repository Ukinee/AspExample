using System.Text;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Storage.ApiServer.Diagnostics;

public class EndpointsWithMissingDddFeaturesDiagnostic<TTag, TIdentifier, TEntity>(
    DddDefinition<TIdentifier, TEntity> dddDefinition,
    ApiServerDefinition<TTag, TIdentifier, TEntity> apiServerDefinition,
    IReadOnlyCollection<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> endpointsWithMissingDddFeatures
) : IDiagnostic
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public IReadOnlyCollection<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> EndpointsWithMissingDddFeatures { get; } = endpointsWithMissingDddFeatures;
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => apiServerDefinition;
    public string Code => ApiServerDiagnosticCodes.EndpointsWithMissingDddFeatures;

    public string Format()
    {
        var builder = new StringBuilder();
        var indentation = "  ";

        builder.AppendLine($"Found {EndpointsWithMissingDddFeatures.Count} endpoints with missing DDD features:");

        foreach (var endpoint in EndpointsWithMissingDddFeatures)
        {
            builder.Append(indentation);
            builder.AppendLine($"{endpoint.Key} at {endpoint.DeclarationContext.ToShortString()}");

            if (!string.IsNullOrEmpty(endpoint.Key))
                builder.AppendLine($"{indentation}{indentation}{endpoint.DependencyRegistrationHint}");
        }
        
        return builder.ToString();
    }
}
