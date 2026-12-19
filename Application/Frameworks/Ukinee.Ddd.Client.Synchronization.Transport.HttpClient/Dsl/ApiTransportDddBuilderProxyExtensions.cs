using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Client.Synchronization.Dsl;
using Ukinee.Ddd.Client.Synchronization.Implementations;
using Ukinee.Ddd.Client.Synchronization.Transport.HttpClient.Services;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Client.Synchronization.Transport.HttpClient.Dsl;

public static class ApiTransportDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TResponse>(ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> builder)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TResponse : class
    {
        public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> AddLeafSynchronizationExecutor(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            var dddDefinition = builder.FeatureAggregate;
            Debug.Assert(nameof(AddLeafSynchronizationExecutor) == DslConstants.Extensions.Synchronization.Client.AddLeafSynchronizationExecutor);

            methodName ??= nameof(AddLeafSynchronizationExecutor);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Extensions.Synchronization.Client.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
            SynchronizationSotRegisterer<TEntity>.TryAdd(dddDefinition.Parent.Parent, declarationContext);

            var feature = dddDefinition.GetOrCreate(DslConstants.Extensions.Synchronization.Client.Services, declarationContext);

            feature.AddService<CatchUpService<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>, ICatchUpService<TIdentifier, TEntity>>(
                declarationContext,
                ServiceLifetime.Singleton
            );

            feature.AddService<SimpleHttpEntitySynchronizer<TTag, TIdentifier, TEntity, TResponse>,
                IEntityResyncService<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>>(
                declarationContext,
                ServiceLifetime.Scoped
            );

            return builder;
        }
    }
}
