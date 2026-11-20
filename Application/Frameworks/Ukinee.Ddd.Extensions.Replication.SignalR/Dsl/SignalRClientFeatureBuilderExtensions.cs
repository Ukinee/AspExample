using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.Extensions.Replication.SignalR.Contracts;
using Ukinee.Ddd.Extensions.Replication.SignalR.Services;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.SignalR.Client.Dsl;

namespace Ukinee.Ddd.Extensions.Replication.SignalR.Dsl;

public static class SignalRClientFeatureBuilderExtensions
{
    extension<TTag, THubTag, TIdentifier, TEntity>(SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    {
        public SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity> RegisterVersionedReplicationSource()
        {
            IEnumerable<ServiceDescriptor> extensions = [
                ..PayloadHelper.Singleton<IVersionedSignalRMethodsHandler<THubTag, TIdentifier, TEntity>, VersionedSignalRSyncSource<THubTag, TIdentifier, TEntity>>(),
            ];
            
            return builder.AddRegisterer<HubConnectionRegisterer<THubTag, TIdentifier, TEntity>>(extensions);
        }
    }
}
