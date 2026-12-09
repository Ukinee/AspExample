using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Storage.ApiServer.Diagnostics;

public class DuplicateEndpointsDiagnostic<TTag, TIdentifier, TEntity>(
    ApiServerDefinition<TTag, TIdentifier, TEntity> definition,
    IReadOnlyCollection<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> duplicateEndpoints
) : IDiagnostic
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public IReadOnlyCollection<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> DuplicateEndpoints { get; } = duplicateEndpoints;
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public object Source => definition;

    public string Format(IndentationHelper helper)
    {
        return "Duplicate Endpoints";
    }
}
