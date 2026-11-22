using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;

namespace Ukinee.Ddd.Local.Extensions.Authorization.AspNetCore.Dsl;

public static class ApiServerFeatureBuilderProxyExtensions
{
    extension<TIdentifier, TEntity, TResponse>(ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> originalBuilder)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WrapInPolicyAuth(AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition)
        {
            return new ApiServerFeatureBuilderAuthWrapper<TIdentifier, TEntity, TResponse>(originalBuilder.Feature, policyDefinition);
        }
    }
}
