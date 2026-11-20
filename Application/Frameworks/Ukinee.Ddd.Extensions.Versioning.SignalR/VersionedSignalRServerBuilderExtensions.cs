using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Dsl;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.Extensions.Versioning.SignalR;

public static class VersionedSignalRServerBuilderExtensions
{
    extension<THub, TTag, TIdentifier, TEntity, TRequest>(SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest> definition)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TRequest : ISignalRSubscribeRequest
    where THub : HubBase
    where TIdentifier : notnull
    {
        public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest> WithRealTimeVersionedUpdateSink()
        {
            definition.SetSignalRSink<VersionedImmediateUpdateSignalRSink<THub, TIdentifier, TEntity, THub>>();

            return definition;
        }
    }
}
