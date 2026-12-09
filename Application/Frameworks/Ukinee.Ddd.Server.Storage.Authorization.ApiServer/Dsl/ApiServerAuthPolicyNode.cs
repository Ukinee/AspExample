using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Ddd.Server.Storage.ApiServer.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Domain;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Storage.Authorization.ApiServer.Dsl;

public class ApiServerAuthPolicyNode<TTag, TIdentifier, TEntity>(
    DeclarationPlace declarationPlace,
    ApiServerDefinition<TTag, TIdentifier, TEntity>  definition,
    AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition
) : IApiServerConfigurator<TTag, TIdentifier, TEntity>, IValidatorNode
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        foreach (var endpointDefinition in definition.Endpoints.Where(d =>
                     d.EndpointType is not (EndpointType.Create or EndpointType.Delete or EndpointType.Update or EndpointType.Read)
                 ))
        {
            var diagnostic = new GeneralDiagnostic(
                DiagnosticSeverity.Information,
                this,
                $"'{endpointDefinition.Key}' has {endpointDefinition.EndpointType} {nameof(ApiServerEndpointDefinition<,,>.EndpointType)} and auth cannot be configured because of it. This is fine, but make sure to configure AspNet auth yourself."
            );

            sink.Report(diagnostic);
        }
    }

    public void ConfigureGroup(ILogger logger, RouteGroupBuilder groupBuilder) { }

    public void ConfigureEndpoint(ILogger logger, ApiServerEndpointDefinition<TTag, TIdentifier, TEntity> endpointDefinition)
    {
        if (endpointDefinition.EndpointType == EndpointType.CustomRequireDddFeature)
            return;

        endpointDefinition.Configurations.Add(Configure);

        return;

        void Configure(RouteHandlerBuilder builder)
        {
            ApiAuthorizationHelper.ApplyPolicy(builder, policyDefinition, endpointDefinition.EndpointType);
        }
    }
}
