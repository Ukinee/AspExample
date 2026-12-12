using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Ddd.Server.Storage.ApiServer.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Domain;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Storage.Authorization.ApiServer.Dsl;

public class ApiServerAuthPolicyNode<TTag, TIdentifier, TEntity>(
    DeclarationContext declarationContext,
    ApiServerDefinition<TTag, TIdentifier, TEntity> definition,
    AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition
) : IApiServerConfigurator<TTag, TIdentifier, TEntity>, IExtensionNode
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;

    public string ToStructuredString(TraversalContext context)
    {
        using (context.ContextScope(DeclarationContext))
        {
            var builder = new StringBuilder();

            context.AddHeader(this, builder);

            foreach (var endpointDefinition in definition.Endpoints.Where(d =>
                         d.EndpointType is not (EndpointType.Create or EndpointType.Delete or EndpointType.Update or EndpointType.Read)
                     ))
            {
                var diagnostic = new CustomEndpointAuthDiagnostic(endpointDefinition.Key, endpointDefinition.EndpointType);

                context.Report(diagnostic);
            }

            return builder.ToString();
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
