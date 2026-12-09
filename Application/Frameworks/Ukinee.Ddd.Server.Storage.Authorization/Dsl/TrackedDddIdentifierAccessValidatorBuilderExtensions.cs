using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.Storage.Authorization.Domain;
using Ukinee.Ddd.Server.Storage.Authorization.Implementations;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Server.Storage.Authorization.Dsl;

public static class TrackedDddIdentifierAccessValidatorBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TDefinition>(ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition> validatorBuilder)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    where TDefinition : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessProvidersAndTaggerFromPolicy(
            AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(SetAccessProvidersAndTaggerFromPolicy);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var policy = AuthorizationPolicy.Compile(policyDefinition);

            var builder = validatorBuilder.SetAccessExpressionProvider<PolicyEntityAccessExpressionProvider<TIdentifier, TEntity>>(
                ServiceLifetime.Singleton,
                definition =>
                {
                    definition.AddService(policyDefinition, declarationPlace);
                    definition.AddService(policy, declarationPlace);
                },
                methodName,
                filePath,
                lineNumber
            );

            builder.SetEntityTagger<EntityAccessTagger<TIdentifier, TEntity>>(ServiceLifetime.Singleton, methodName, filePath, lineNumber);

            return builder;
        }
    }
}
