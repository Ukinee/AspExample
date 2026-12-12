using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Storage.Authorization.ApiServer.Dsl;

public class CustomEndpointAuthDiagnostic(string key, EndpointType endpointType) : IDiagnostic
{
    public DiagnosticSeverity Severity { get; }

    public INode Source { get; }

    public string Code { get; }

    public string Format(string indentation) =>
        $"'{key}' has {endpointType} {nameof(ApiServerEndpointDefinition<,,>.EndpointType)} and auth cannot be configured because of it. This is fine, but make sure to configure AspNet auth yourself.";
}
