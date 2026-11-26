using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;
using Ukinee.Ddd.Local.Extensions.Authorization.Implementations;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Dsl;

public static class TrackedDddIdentifierAccessValidatorBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TDefinition>(ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition> validatorBuilder)
    where TIdentifier : struct
    where TEntity : class, IEntity<TIdentifier>
    where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
    {
        public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessProvidersAndTaggerFromPolicy(
            AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition
        )
        {
            var policy = AuthorizationPolicy.Compile(policyDefinition);

            IEnumerable<ServiceDescriptor> extensions = [ServiceDescriptor.Singleton(policyDefinition), ServiceDescriptor.Singleton(policy)];

            var builder = validatorBuilder.SetAccessExpressionProvider<AggregatingEntityAccessExpressionProvider<TIdentifier, TEntity>>(extensions);

            builder.SetEntityTagger<EntityAccessTagger<TIdentifier, TEntity>>();
            
            return builder;
        }
    }
}
