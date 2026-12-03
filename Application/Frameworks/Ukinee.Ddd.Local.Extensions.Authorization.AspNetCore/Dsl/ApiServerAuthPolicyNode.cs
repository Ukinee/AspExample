using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.AspNetCore.Contracts;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;

namespace Ukinee.Ddd.Local.Extensions.Authorization.AspNetCore.Dsl;

public class ApiServerAuthPolicyNode<TTag, TIdentifier, TEntity>(
    DeclarationPlace declarationPlace,
    AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition
) : EmptyDslNode(declarationPlace), IApiServerConfigurator<TTag, TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
{
    public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        var definition = Parent as ApiServerDefinition<TTag, TIdentifier, TEntity>;

        if (definition is null)
        {
            var diagnostic = new GeneralDiagnostic(
                DiagnosticSeverity.Warning,
                this,
                $"{nameof(ApiServerAuthPolicyNode<,,>)} expects {nameof(ApiServerDefinition<,,>)} as parent. Cannot validate endpoint's keys"
            );

            sink.Report(diagnostic);

            return;
        }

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

    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy) { }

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
