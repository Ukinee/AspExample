using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Extensions.Replication.SignalRNotificationClient.Contracts;
using Ukinee.Ddd.Extensions.Replication.SignalRNotificationClient.Services;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Dsl;
using Ukinee.Ddd.Extensions.Versioning.Local.Dsl;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.SignalR.Client.Dsl;

namespace Ukinee.Ddd.Extensions.Replication.SignalRNotificationClient.Dsl;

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
            methodName ??= nameof(RegisterSynchronizationNotificationSource);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            SyncConsumerConsistencyValidatorHelper.AddIfNotExists<TTag, TIdentifier, TEntity>(builder.FeatureAggregate.Parent, declarationPlace);
            builder.FeatureAggregate.Extensions.Add(new ClientSynchronizationNotificationSource(declarationPlace));

            return builder.AddRegisterer<VersionedHubConnectionRegisterer<THubTag, TIdentifier, TEntity>>(
                feature =>
                {
                    feature.AddService<VersionedSignalRSyncSource<THubTag, TIdentifier, TEntity>, IVersionedSignalRMethodsHandler<THubTag, TIdentifier, TEntity>>(
                        declarationPlace,
                        builder.ServiceLifetime
                    );
                },
                methodName,
                filePath,
                lineNumber
            );
        }
    }
}
