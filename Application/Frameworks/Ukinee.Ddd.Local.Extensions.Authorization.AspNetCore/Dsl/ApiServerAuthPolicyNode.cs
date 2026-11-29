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
    bool throwOnUnexpectedEndpoint,
    DeclarationPlace declarationPlace,
    AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition,
    IReadOnlyDictionary<string, AuthorizedOperation> dddFeatureKeyToOperation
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

        foreach (var endpointDefinition in definition.Endpoints)
        {
            if (dddFeatureKeyToOperation.ContainsKey(endpointDefinition.Key))
                continue;

            var diagnostic = new GeneralDiagnostic(
                DiagnosticSeverity.Warning,
                this,
                $"'{endpointDefinition.Key}' is not defined in '{nameof(dddFeatureKeyToOperation)}'. This is fine for custom endpoints, but make sure to configure AspNet auth yourself."
            );

            sink.Report(diagnostic);
        }
    }

    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
    }

    public void ConfigureGroup(ILogger logger, RouteGroupBuilder groupBuilder) { }

    public void ConfigureEndpoint(ILogger logger, ApiServerEndpointDefinition<TTag, TIdentifier, TEntity> endpointDefinition)
    {
        var hasOperation = dddFeatureKeyToOperation.TryGetValue(endpointDefinition.Key, out var operation);

        if (hasOperation == false && throwOnUnexpectedEndpoint)
            throw new InternalDslException(DeclarationPlace, $"{nameof(dddFeatureKeyToOperation)} does not declare operation for {endpointDefinition.Key}.");

        if (hasOperation)
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation(
                    "Endpoint with key '{Key}' cannot be configured via policy because it's key not defined in {DddFeatureKeyToOperationName}",
                    endpointDefinition.Key,
                    nameof(dddFeatureKeyToOperation)
                );

            return;
        }

        endpointDefinition.Configurations.Add(Configure);

        return;

        void Configure(RouteHandlerBuilder builder)
        {
            ApiAuthorizationHelper.ApplyPolicy(builder, policyDefinition, operation);
        }
    }
}
