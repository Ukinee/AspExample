using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Storage.ApiServer.Diagnostics;

public class MissingDddDefinitionSiblingForApiServer<TTag, TIdentifier, TEntity>(ApiServerDefinition<TTag, TIdentifier, TEntity> definition) : IDiagnostic
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => definition;
    public string Code => DslConstants.Core.Storage.ApiServer.Diagnostics.MissingDddDefinitionSiblingForApiServer;

    public string Format()
    {
        return $"ApiServer requires {nameof(DddDefinition<,>)} as a sibling. Use .Ddd to register it";
    }
}
