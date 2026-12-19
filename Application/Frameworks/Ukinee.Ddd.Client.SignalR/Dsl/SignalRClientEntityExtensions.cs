using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Client.SignalR.Dsl;

public class SignalRClientBuilderProxy<TTag, TIdentifier, TEntity, TDefinition>(TDefinition definition)
where TEntity : class, IEntity<TIdentifier>
where TDefinition : ApiTransportEntityModule<TTag, TIdentifier, TEntity> // todo: to base class to support future signalr and rpc
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public TDefinition Register<THubTag>(
        Func<SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity>,
            SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity>> factory,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);
        var serviceLifetime = ServiceLifetime.Singleton;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.SignalR.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = new SignalRClientDefinition(declarationContext, definition);
        definition.FeatureNodes.Add(feature);

        var builder = new SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity>(feature, serviceLifetime);

        factory.Invoke(builder);

        return definition;
    }
}

public static class SignalRClientEntityExtensions
{
    extension<TTag, TIdentifier, TEntity>(ApiTransportEntityModule<TTag, TIdentifier, TEntity> apiEntityModule)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public SignalRClientBuilderProxy<TTag, TIdentifier, TEntity, ApiTransportEntityModule<TTag, TIdentifier, TEntity>> SignalRNotificationClient =>
            new SignalRClientBuilderProxy<TTag, TIdentifier, TEntity, ApiTransportEntityModule<TTag, TIdentifier, TEntity>>(apiEntityModule);
    }
}
