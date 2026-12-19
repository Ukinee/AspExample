using System.Diagnostics;
using System.Runtime.CompilerServices;
using Ukinee.Ddd.Client.SignalR.Dsl;
using Ukinee.Ddd.Client.Synchronization.Dsl;
using Ukinee.Ddd.Client.Synchronization.SignalR.Contracts;
using Ukinee.Ddd.Client.Synchronization.SignalR.Services;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Client.Synchronization.SignalR.Dsl;

public static class SignalRClientFeatureBuilderExtensions
{
    extension<TTag, THubTag, TIdentifier, TEntity>(SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    {
        public SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity> RegisterSynchronizationNotificationSource(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            Debug.Assert(nameof(RegisterSynchronizationNotificationSource) == DslConstants.Extensions.Synchronization.Client.RegisterSynchronizationNotificationSource);
            methodName ??= nameof(RegisterSynchronizationNotificationSource);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Extensions.Synchronization.Client.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
            SynchronizationSotRegisterer<TEntity>.TryAdd(builder.FeatureAggregate.Parent.Parent, declarationContext);
            builder.FeatureAggregate.Extensions.Add(new ClientSynchronizationNotificationSource(declarationContext));

            return builder.AddRegisterer<VersionedHubConnectionRegisterer<THubTag, TIdentifier, TEntity>>(
                feature =>
                {
                    feature.AddService<VersionedSignalRSyncSource<THubTag, TIdentifier, TEntity>, IVersionedSignalRMethodsHandler<THubTag, TIdentifier, TEntity>>(
                        declarationContext,
                        builder.ServiceLifetime
                    );
                },
                methodName,
                filePath,
                lineNumber,
                featureInformation.Key
            );
        }
    }
}
