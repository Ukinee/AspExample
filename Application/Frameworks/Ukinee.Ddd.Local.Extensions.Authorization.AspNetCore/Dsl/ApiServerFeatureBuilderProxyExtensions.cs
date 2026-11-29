using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;

namespace Ukinee.Ddd.Local.Extensions.Authorization.AspNetCore.Dsl;

public static class ApiServerFeatureBuilderProxyExtensions
{
    private static readonly IReadOnlyDictionary<string, AuthorizedOperation> DddOperations = new Dictionary<string, AuthorizedOperation>() {
        [DddConstants.EntityRemover] = AuthorizedOperation.Delete,
        [DddConstants.Reader] = AuthorizedOperation.Read,
        [DddConstants.PayloadEntityUpdaters] = AuthorizedOperation.Update,
        [DddConstants.EnsureExists] = AuthorizedOperation.Create,
        [DddConstants.EntityCreator] = AuthorizedOperation.Create,
    };

    extension<TTag, TIdentifier, TEntity, TResponse>(ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> originalBuilder)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> SetPolicyAuth(
            AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition,
            IReadOnlyDictionary<string, AuthorizedOperation>? operations = null,
            bool throwOnUnexpectedEndpoint = true,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            var declarationPlace = new DeclarationPlace(filePath, lineNumber);
            
            operations ??= DddOperations;

            if (originalBuilder.Feature.Parent is not DslNode<DslNode> concrete)
            {
                throw new InternalDslException(
                    declarationPlace,
                    $"{nameof(SetPolicyAuth)} expects {nameof(ApiServerFeatureBuilder<,,,>)} to be child of base type {typeof(DslNode<DslNode>).Name}"
                );
            }

            var policyNode = new ApiServerAuthPolicyNode<TTag, TIdentifier, TEntity>(
                throwOnUnexpectedEndpoint,
                declarationPlace,
                policyDefinition,
                operations
            );

            concrete.Add(policyNode);

            return originalBuilder;
        }
    }
}
