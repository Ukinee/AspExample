using Ukinee.Ddd.Common.Dsl.Core;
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
    public INode Source => definition;
    public string Code { get; }

    public string Format(string indentation)
    {
        throw new NotImplementedException();
    }
}

public class MissingDddDefinitionSiblingForApiServer<TTag, TIdentifier, TEntity>(ApiServerDefinition<TTag, TIdentifier, TEntity> definition) : IDiagnostic
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => definition;
    public string Code { get; }

    public string Format(string indentation)
    {
        return $"{indentation}ApiServer node requires {nameof(DddDefinition<,>)} as a sibling. Use .Ddd to register it";
    }
}
