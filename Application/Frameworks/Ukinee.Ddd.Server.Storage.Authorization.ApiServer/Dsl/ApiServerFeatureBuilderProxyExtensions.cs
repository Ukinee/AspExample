using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Ddd.Server.Storage.Authorization.Domain;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Server.Storage.Authorization.ApiServer.Dsl;

public static class ApiServerFeatureBuilderProxyExtensions
{
    extension<TTag, TIdentifier, TEntity, TResponse>(ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> originalBuilder)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> SetPolicyAuth(
            AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string? methodName = null
        )
        {
            methodName ??= nameof(SetPolicyAuth);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Core.Storage.Authorization.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var policyNode = new ApiServerAuthPolicyNode<TTag, TIdentifier, TEntity>(
                declarationContext,
                originalBuilder.Feature,
                policyDefinition
            );

            originalBuilder.Feature.Configurators.Add(policyNode);
            originalBuilder.Feature.Extensions.Add(policyNode);

            return originalBuilder;
        }
    }
}
