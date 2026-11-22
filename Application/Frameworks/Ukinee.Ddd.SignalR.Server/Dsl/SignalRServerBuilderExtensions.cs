using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.SignalR.Server.Dsl;

public static class SignalRServerBuilderExtensions
{


    extension<THub, TTag, TIdentifier, TEntity>(SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> definition)
    where TEntity : class, IEntity<TIdentifier>
    where THub : HubBase
    where TIdentifier : notnull
    {
        public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> WithRealTimeSink()
        {
            definition.SetSignalRSink<ImmediateUpdateSignalRSink<THub, TIdentifier, TEntity>>();

            return definition;
        }
    }
}
