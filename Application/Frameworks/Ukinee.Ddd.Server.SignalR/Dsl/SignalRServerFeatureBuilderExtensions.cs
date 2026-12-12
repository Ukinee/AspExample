using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.SignalR.Dsl;

public static class SignalRServerFeatureBuilderExtensions
{
    extension<THub, TTag, TIdentifier, TEntity>(ISinkRegisterer<THub, TTag, TIdentifier, TEntity> registerer)
    where THub : HubBase
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> WithImmediateSink(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithImmediateSink);

            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
var declarationContext = new DeclarationContext(declarationPlace, null);

            var builder = registerer.SetSignalRSink<ImmediateUpdateSignalRSink<THub, TIdentifier, TEntity>>(methodName, filePath, lineNumber);
            builder.FeatureAggregate.Extensions.Add(new ServerClientSyncNotificationSource(declarationContext));

            return builder;
        }
    }
}
