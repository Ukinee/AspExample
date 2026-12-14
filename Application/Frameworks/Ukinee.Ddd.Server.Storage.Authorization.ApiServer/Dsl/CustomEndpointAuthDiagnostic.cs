using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Storage.Authorization.ApiServer.Dsl;

public class CustomEndpointAuthDiagnostic(string key, INode node, EndpointType endpointType) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Information;

    public INode Source { get; } = node;

    public string Code => "APIAUTH001";

    public string Format() =>
        $"'{key}' has {endpointType} {nameof(ApiServerEndpointDefinition<,,>.EndpointType)} and auth cannot be configured because of it. This is fine, but make sure to configure AspNet auth yourself.";
}
