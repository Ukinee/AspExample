using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Storage.ApiServer.Diagnostics;

public class EndpointsWithMissingDddFeaturesDiagnostic<TTag, TIdentifier, TEntity>(
    DddDefinition<TIdentifier, TEntity> dddDefinition,
    ApiServerDefinition<TTag, TIdentifier, TEntity> apiServerDefinition,
    IReadOnlyCollection<ApiServerEndpointDefinition<TTag,TIdentifier,TEntity>> endpointsWithMissingDddFeatures
) : IDiagnostic
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public IReadOnlyCollection<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> EndpointsWithMissingDddFeatures { get; } = endpointsWithMissingDddFeatures;
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => apiServerDefinition;
    public string Code { get; }

    public string Format(string indentation)
    {
        throw new NotImplementedException();
    }
}
