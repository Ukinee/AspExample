using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Implementations;

namespace Ukinee.Ddd.Server.Storage.Authorization.Domain;

public static class AuthorizationHelperDi
{
    public static IEnumerable<ServiceDescriptor> GetDescriptors<TIdentifier, TEntity>(AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition)
    where TEntity : class, IEntity<TIdentifier>
    {
        var policy = AuthorizationPolicy.Compile(policyDefinition);

        yield return ServiceDescriptor.Singleton(policyDefinition);

        yield return ServiceDescriptor.Singleton(policy);

        yield return ServiceDescriptor.Singleton<IEntityAccessExpressionProvider<TIdentifier, TEntity>,
            PolicyEntityAccessExpressionProvider<TIdentifier, TEntity>>();
    }
}
