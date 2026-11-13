using Microsoft.AspNetCore.SignalR;
using Ukinee.Infrastructure.Ddd.Common.Entities;

namespace Ukinee.Ddd.DependencyInjection.EntityFeatures.SignalRServer;

public static class SignalRServerBuilderExtensions
{
    extension<THub, TTag, TIdentifier, TEntity, TRequest, TViewModel>(SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest, TViewModel> definition)
    where TEntity : class, IEntity<TIdentifier>
    where TRequest : ISignalRSubscribeRequest
    where THub : HubBase
    where TIdentifier : notnull
    {
        public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest, TViewModel> WithBatchedSink()
        {
            definition.SetSignalRSink<BatchedSignalRSink<TRequest, TIdentifier, TEntity, TViewModel, THub>>();

            return definition;
        }

        public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest, TViewModel> WithRealTimeSink()
        {
            definition.SetSignalRSink<VersionedImmediateSignalRSink<,,,>>();

            return definition;
        }
    }
}
