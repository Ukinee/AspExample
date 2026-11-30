using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.SignalR.Server.Dsl;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.Extensions.Versioning.SignalR;

public static class VersionedSignalRServerBuilderExtensions
{
    extension<THub, TTag, TIdentifier, TEntity>(ISinkRegisterer<THub, TTag, TIdentifier, TEntity> definition)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where THub : HubBase
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> WithImmediateVersionedUpdateSink(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithImmediateVersionedUpdateSink);   
            return definition.SetSignalRSink<VersionedImmediateUpdateSignalRSink<THub, TIdentifier, TEntity>>(methodName, filePath, lineNumber);
        }
    }
}
