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
using Ukinee.Dsl.Core.Core;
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
            var module = builder.FeatureAggregate;

            methodName ??= nameof(AddLeafSynchronizationExecutor);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
var declarationContext = new DeclarationContext(declarationPlace, null);
            SyncSotHelper.AddIfNotExists<TEntity>(module.Parent.Parent, declarationContext);
            module.Extensions.Add(new ClientSynchronizationCatchUpService(declarationContext));

            var feature = module.GetOrCreate(DddConstants.Synchronization.Services, declarationContext);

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
