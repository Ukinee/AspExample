using System.Diagnostics;
using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.SignalR.Dsl;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Ddd.Server.Synchronization.SignalR;

public static class VersionedSignalRServerBuilderExtensions
{
    extension<THub, TTag, TIdentifier, TEntity>(ISinkRegisterer<THub, TTag, TIdentifier, TEntity> definition)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where THub : HubBase
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> WithImmediateVersionedSink(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            Debug.Assert(nameof(WithImmediateVersionedSink) == DslConstants.Extensions.Synchronization.Server.WithImmediateVersionedSink);
            methodName ??= nameof(WithImmediateVersionedSink);

            var featureInformation = new FeatureInformation(DslConstants.Extensions.Synchronization.Server.Feature);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var featureBuilder = definition.SetSignalRSink<VersionedImmediateUpdateSignalRSink<THub, TIdentifier, TEntity>>(
                null,
                methodName,
                filePath,
                lineNumber
            );

            featureBuilder.FeatureAggregate.Extensions.Add(new ServerClientSyncNotificationSource(declarationContext));

            return featureBuilder;
        }
    }
}
