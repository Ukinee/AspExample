using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.Common.UseCases.Contracts;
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
    public DddBuilder(
        IDddSourceOfTruth sourceOfTruth,
        DddDefinition<TIdentifier, TEntity> featureAggregate,
        bool throwOnTransaction,
        ServiceLifetime serviceLifetime
    )
    {
        SourceOfTruth = sourceOfTruth;
        FeatureAggregate = featureAggregate;
        ThrowOnTransaction = throwOnTransaction;
        ServiceLifetime = serviceLifetime;
    }

    public ServiceLifetime ServiceLifetime { get; }
    public IDddSourceOfTruth SourceOfTruth { get; }
    public DddDefinition<TIdentifier, TEntity> FeatureAggregate { get; }
    public bool ThrowOnTransaction { get; }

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

        var sotDefinition = SourceOfTruth.EditAggregate.GetOrCreate(key, declarationPlace);

        sotDefinition.AddServiceReference<TInterface, IEntityCreator<TEntity, TPayload>>(
            declarationPlace,
            ServiceLifetime
        );

        // ServiceDescriptor.Singleton<IEntityCreator<TEntity, TPayload>, TInterface>();

        sotDefinition.AddService<CreateEntityUseCase<TEntity, TPayload>, ICreateEntityUseCase<TEntity, TPayload>>(
            declarationPlace,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionCreateEntityUseCaseDecorator<TTag, TEntity, TPayload>, ICreateEntityUseCase<TEntity, TPayload>>(
                declarationPlace,
                DddConstants.TransactionDecoratorsOrderByWeight
            );

        extensions?.Invoke(definition);
    }

    protected void AddPayloadEntityUpdateFeature<TInterface, TImplementation, TPayload>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TInterface : class, IEntityPayloadUpdater<TIdentifier, TEntity, TPayload>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(AddPayloadEntityUpdateFeature);
        var key = DddConstants.PayloadUpdateFeature<TPayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition.AddService<TImplementation, TInterface>(declarationPlace, ServiceLifetime);

        var sotDefinition = SourceOfTruth.EditAggregate.GetOrCreate(key, declarationPlace);

        sotDefinition.AddServiceReference<TInterface, IEntityPayloadUpdater<TIdentifier, TEntity, TPayload>>(
            declarationPlace,
            ServiceLifetime
        );

        sotDefinition.AddService<UpdateEntityUseCase<TIdentifier, TEntity, TPayload>, IUpdateEntityUseCase<TIdentifier, TEntity, TPayload>>(
            declarationPlace,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TPayload>, IUpdateEntityUseCase<TIdentifier, TEntity, TPayload>>(
                declarationPlace,
                DddConstants.TransactionDecoratorsOrderByWeight
            );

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

        var sotDefinition = SourceOfTruth.EditAggregate.GetOrCreate(key, declarationPlace);

        sotDefinition.AddServiceReference<TInterface, IEntityRemover<TIdentifier, TEntity>>(
            declarationPlace,
            ServiceLifetime
        );

        sotDefinition.AddService<RemoveEntityUseCase<TIdentifier, TEntity>, IRemoveEntityUseCase<TIdentifier, TEntity>>(
            declarationPlace,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionRemoveEntityUseCaseDecorator<TTag, TIdentifier, TEntity>, IRemoveEntityUseCase<TIdentifier, TEntity>>(
                declarationPlace,
                DddConstants.TransactionDecoratorsOrderByWeight
            );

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
        
        var sotDefinition = SourceOfTruth.EditAggregate.GetOrCreate(key, declarationPlace);

        sotDefinition.AddServiceReference<TImplementation, IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>>(
            declarationPlace,
            ServiceLifetime
        );

        sotDefinition.AddService<EnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>, IEnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>>(
            declarationPlace,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionEnsureExistsEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TCreatePayload>, IEnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>>(
                declarationPlace,
                DddConstants.TransactionDecoratorsOrderByWeight
            );

        extensions?.Invoke(definition);
    }
}
