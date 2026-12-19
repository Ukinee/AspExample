using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Ddd.Common.Dsl;

public abstract class DddBuilder<TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public DddBuilder(
        IEntityModuleNode moduleNode,
        DddDefinition<TIdentifier, TEntity> featureAggregate,
        bool throwOnTransaction,
        ServiceLifetime serviceLifetime,
        string featureKey
    )
    {
        ModuleNode = moduleNode;
        FeatureAggregate = featureAggregate;
        ThrowOnTransaction = throwOnTransaction;
        ServiceLifetime = serviceLifetime;
        FeatureKey = featureKey;
    }

    public ServiceLifetime ServiceLifetime { get; }
    public string FeatureKey { get; }
    public IEntityModuleNode ModuleNode { get; }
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
        var key = DslConstants.Core.Storage.Ddd.CreatorFeature<TPayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        definition.AddService<TImplementation, TInterface>(declarationContext, ServiceLifetime);

        var sotDefinition = ModuleNode.EditServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<TInterface, IEntityCreator<TEntity, TPayload>>(
            declarationContext,
            ServiceLifetime
        );

        sotDefinition.AddService<CreateEntityUseCase<TEntity, TPayload>, ICreateEntityUseCase<TEntity, TPayload>>(
            declarationContext,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionCreateEntityUseCaseDecorator<TTag, TEntity, TPayload>, ICreateEntityUseCase<TEntity, TPayload>>(
                declarationContext,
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
        var key = DslConstants.Core.Storage.Ddd.PayloadUpdateFeature<TPayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        definition.AddService<TImplementation, TInterface>(declarationContext, ServiceLifetime);

        var sotDefinition = ModuleNode.EditServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<TInterface, IEntityPayloadUpdater<TIdentifier, TEntity, TPayload>>(
            declarationContext,
            ServiceLifetime
        );

        sotDefinition.AddService<UpdateEntityUseCase<TIdentifier, TEntity, TPayload>, IUpdateEntityUseCase<TIdentifier, TEntity, TPayload>>(
            declarationContext,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TPayload>, IUpdateEntityUseCase<TIdentifier, TEntity, TPayload>>(
                declarationContext,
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
        var key = DslConstants.Core.Storage.Ddd.EntityRemover;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        definition.AddService<TImplementation, TInterface>(declarationContext, ServiceLifetime);

        var sotDefinition = ModuleNode.EditServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<TInterface, IEntityRemover<TIdentifier, TEntity>>(
            declarationContext,
            ServiceLifetime
        );

        sotDefinition.AddService<RemoveEntityUseCase<TIdentifier, TEntity>, IRemoveEntityUseCase<TIdentifier, TEntity>>(
            declarationContext,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionRemoveEntityUseCaseDecorator<TTag, TIdentifier, TEntity>, IRemoveEntityUseCase<TIdentifier, TEntity>>(
                declarationContext,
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
        var key = DslConstants.Core.Storage.Ddd.EnsureExistsFeature<TCreatePayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        definition.AddService<TImplementation, TInterface>(declarationContext, ServiceLifetime);

        var sotDefinition = ModuleNode.EditServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<TImplementation, IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>>(
            declarationContext,
            ServiceLifetime
        );

        sotDefinition.AddService<EnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>, IEnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>>(
            declarationContext,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition
                .Decorate<TransactionEnsureExistsEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TCreatePayload>,
                    IEnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>>(
                    declarationContext,
                    DddConstants.TransactionDecoratorsOrderByWeight
                );

        extensions?.Invoke(definition);
    }
}
