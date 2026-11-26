using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.SignalR.Client.Dsl;

public class SignalRClientBuilderProxy<TTag, TIdentifier, TEntity, TDefinition>(TDefinition definition)
where TEntity : class, IEntity<TIdentifier>
where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public EntityDefinition<TTag, TIdentifier, TEntity> Register<THubTag>(
        Func<SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity>,
            SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity>> factory
    )
    {
        var feature = new SignalRClientDefinition();

        var builder = new SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity>(feature);

        factory.Invoke(builder);

        definition.Features.Add(builder.Feature);

        return definition;
    }
}

public static class SignalRClientEntityExtensions
{
    extension<TTag, TIdentifier, TEntity>(RemoteEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public SignalRClientBuilderProxy<TTag, TIdentifier, TEntity, RemoteEntityDefinition<TTag, TIdentifier, TEntity>> SignalRClient =>
            new SignalRClientBuilderProxy<TTag, TIdentifier, TEntity, RemoteEntityDefinition<TTag, TIdentifier, TEntity>>(definition);
    }
}
