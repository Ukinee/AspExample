using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Local.AspNetCore.Diagnostics;

public class EndpointsWithMissingDddFeatures<TTag, TIdentifier, TEntity>(
    DddDefinition<TIdentifier, TEntity> dddDefinition,
    ApiServerDefinition<TTag, TIdentifier, TEntity> apiServerDefinition,
    IReadOnlyCollection<ApiServerEndpointDefinition<TTag,TIdentifier,TEntity>> endpointsWithMissingDddFeatures
) : IDiagnostic
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public IDslNode Node => apiServerDefinition;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}
