using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.SignalR.Dsl;
using Ukinee.Ddd.Server.SignalR.Services;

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
            methodName ??= nameof(WithImmediateVersionedSink);

            return definition.SetSignalRSink<VersionedImmediateUpdateSignalRSink<THub, TIdentifier, TEntity>>(methodName, filePath, lineNumber);
        }
    }
}
