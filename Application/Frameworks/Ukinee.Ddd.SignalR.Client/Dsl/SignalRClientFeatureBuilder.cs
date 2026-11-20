using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.SignalR.Client.Contracts;

namespace Ukinee.Ddd.SignalR.Client.Dsl;

public class SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public SignalRClientFeatureBuilder(SignalRClientDefinition feature)
    {
        Feature = feature;
    }

    public SignalRClientDefinition Feature { get; }

    public SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity> AddRegisterer<TRegisterer>(
        params IEnumerable<ServiceDescriptor> extensions
    )
    where TRegisterer : class, IHubConnectionRegisterer<THubTag>
    {
        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Singleton<IHubConnectionRegisterer<THubTag>, TRegisterer>(), ..extensions,];

        Feature.Registerers.AddRange(descriptors);

        return this;
    }
}
