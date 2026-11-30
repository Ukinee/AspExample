using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;

namespace Ukinee.Ddd.Common.Dsl;

public static class DddConstants
{
    public const int TransactionDecoratorsOrderByWeight = 1000;
    
    public const string Repository = "Core.Repository";
    public const string EntityRemover = "Core.EntityRemover";

    public const string Reader = "Core.Reader";
    
    public const string PayloadEntityUpdaters = "Core.PayloadEntityUpdaters";
    public const string EnsureExists = "Core.EnsureExists";
    public const string EntityCreator = "Core.EntityCreator";

    public static string CreatorFeature<TPayload>() =>
        $"{EntityCreator}.{typeof(TPayload).Name}";
    
    public static string EnsureExistsFeature<TPayload>() =>
        $"{EnsureExists}.{typeof(TPayload).Name}";

    public static string PayloadUpdateFeature<TPayload>() =>
        $"{PayloadEntityUpdaters}.{typeof(TPayload).Name}";
}

public abstract class DddBuilder<TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public DddBuilder(DddDefinition<TIdentifier, TEntity> featureAggregate, ServiceLifetime serviceLifetime)
    {
        FeatureAggregate = featureAggregate;
        ServiceLifetime = serviceLifetime;
    }

    public ServiceLifetime ServiceLifetime { get; }
    public DddDefinition<TIdentifier, TEntity> FeatureAggregate { get; }

    protected void AddEntityCreateFeature<TInterface, TImplementation, TPayload>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null, 
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    
    )
    where TInterface : class, IEntityCreator<TEntity, TPayload>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(AddEntityCreateFeature);   
        var key = DddConstants.CreatorFeature<TPayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition.AddService<TImplementation, TInterface>(declarationPlace, ServiceLifetime);

        extensions?.Invoke(definition);
    }

    protected void AddPayloadEntityUpdateFeature<TInterface, TImplementation, TUpdatePayload>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null, 
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    
    )
    where TInterface : class, IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(AddPayloadEntityUpdateFeature);   
        var key = DddConstants.PayloadUpdateFeature<TUpdatePayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition.AddService<TImplementation, TInterface>(declarationPlace, ServiceLifetime);

        extensions?.Invoke(definition);
    }

    protected void OverwriteEntityRemover<TInterface, TImplementation>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null, 
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    
    )
    where TInterface : class, IEntityRemover<TIdentifier, TEntity>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(OverwriteEntityRemover);   
        var key = DddConstants.EntityRemover;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition.AddService<TImplementation, TInterface>(declarationPlace, ServiceLifetime);

        extensions?.Invoke(definition);
    }

    protected void AddEnsureExistsFeature<TInterface, TImplementation, TCreatePayload>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null, 
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    
    )
    where TInterface : class, IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(AddEnsureExistsFeature);   
        var key = DddConstants.EnsureExistsFeature<TCreatePayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition.AddService<TImplementation, TInterface>(declarationPlace, ServiceLifetime);

        extensions?.Invoke(definition);
    }
}
