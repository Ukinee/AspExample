using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.SignalR.Contracts;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Client.SignalR.Dsl;

public class SignalRNotificationClientConstants
{
    public const string Registerers = "SignalR.Client.Registerers";
}

public class SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public SignalRClientFeatureBuilder(SignalRClientDefinition featureAggregate, ServiceLifetime serviceLifetime)
    {
        FeatureAggregate = featureAggregate;
        ServiceLifetime = serviceLifetime;
    }

    public SignalRClientDefinition FeatureAggregate { get; }
    public ServiceLifetime ServiceLifetime { get; }

    public SignalRClientFeatureBuilder<TTag, THubTag, TIdentifier, TEntity> AddRegisterer<TRegisterer>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null, 
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    
    )
    where TRegisterer : class, IHubConnectionRegisterer<THubTag>
    {
        methodName ??= nameof(AddRegisterer);   
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var feature = FeatureAggregate.GetOrCreate(SignalRNotificationClientConstants.Registerers, declarationPlace);

        feature.AddService<TRegisterer, IHubConnectionRegisterer<THubTag>>(declarationPlace, ServiceLifetime);

        extensions?.Invoke(feature);

        return this;
    }
}
