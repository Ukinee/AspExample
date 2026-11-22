using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Ddd.Local.Extensions.Authorization.Implementations;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Domain;

public static class AuthorizationHelperDi
{
    public static IEnumerable<ServiceDescriptor> GetDescriptors<TIdentifier, TEntity>(AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition)
    where TEntity : class, IEntity<TIdentifier>
    {
        var policy = AuthorizationPolicy.Compile(policyDefinition);

        yield return ServiceDescriptor.Singleton(policyDefinition);

        yield return ServiceDescriptor.Singleton(policy);

        yield return ServiceDescriptor.Singleton<IEntityAccessExpressionProvider<TIdentifier, TEntity>,
            AggregatingEntityAccessExpressionProvider<TIdentifier, TEntity>>();
    }
}
