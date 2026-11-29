using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;
using Ukinee.Ddd.Local.Extensions.Authorization.Implementations;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Dsl;

public static class TrackedDddIdentifierAccessValidatorBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TDefinition>(ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition> validatorBuilder)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    where TDefinition : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessProvidersAndTaggerFromPolicy(
            AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            var declarationPlace = new DeclarationPlace(filePath, lineNumber);
            var policy = AuthorizationPolicy.Compile(policyDefinition);

            var builder = validatorBuilder.SetAccessExpressionProvider<PolicyEntityAccessExpressionProvider<TIdentifier, TEntity>>(
                null,
                definition =>
                {
                    definition.AddService(policyDefinition, declarationPlace);
                    definition.AddService(policy, declarationPlace);
                },
                filePath,
                lineNumber
            );

            builder.SetEntityTagger<EntityAccessTagger<TIdentifier, TEntity>>(null, filePath, lineNumber);

            return builder;
        }
    }
}
