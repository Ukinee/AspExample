using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Decorators;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;

namespace Ukinee.Ddd.Common.Dsl;

public static class DddNameConstants
{
    public const string Repository = "Core.Repository";
    public const string AccessValidator = "Core.AccessValidator";

    public const string EntityRemover = "Core.EntityRemover";

    // public const string EntityReader = "Core.EntityReader";
    // public const string IdentifierReader = "Core.IdentifierReader";
    public const string LocalReader = "Core.TrackedReader";
    public const string EntityTagger = "Core.EntityTagger";
    public const string DeltaEntityUpdater = "Core.DeltaEntityUpdater";

    public const string PayloadEntityUpdaters = "Core.PayloadEntityUpdaters";
    public const string GetOrCreate = "Core.GetOrCreate";
    public const string EntityCreator = "Core.EntityCreator";

    public static string CreatorFeature<TPayload>() =>
        $"{EntityCreator}.{typeof(TPayload).Name}";

    public static string PayloadUpdateFeature<TPayload>() =>
        $"{PayloadEntityUpdaters}.{typeof(TPayload).Name}";
}

public class DddBuilder<TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public DddBuilder(DddDefinition<TIdentifier, TEntity> featureAggregate, ServiceLifetime serviceLifetime, bool throwOnTransaction)
    {
        FeatureAggregate = featureAggregate;
        ServiceLifetime = serviceLifetime;
        ThrowOnTransaction = throwOnTransaction;
    }

    public ServiceLifetime ServiceLifetime { get; }
    public bool ThrowOnTransaction { get; }
    public DddDefinition<TIdentifier, TEntity> FeatureAggregate { get; }

    public void AddEntityCreateFeature<TImplementation, TPayload>(
        Action<FeatureDefinition>? extensions = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityCreator<TEntity, TPayload>
    {
        var key = DddNameConstants.CreatorFeature<TPayload>();
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition
            .AddService<TUseCase, ICreateEntityUseCase<TEntity, TPayload>>(declarationPlace, ServiceLifetime)
            .AddService<TImplementation, IEntityCreator<TEntity, TPayload>>(declarationPlace, ServiceLifetime);

        var decoratorDefinition = ThrowOnTransaction
            ? DecoratorDefinition.Create<TransactionThrowingEntityCreatorDecorator<TEntity, TPayload>, IEntityCreator<TEntity, TPayload>>()
            : DecoratorDefinition.Create<TransactionCreateEntityUseCaseDecorator<TTag, TEntity, TPayload>, ICreateEntityUseCase<TEntity, TPayload>>();

        definition.Decorators.Add(decoratorDefinition);

        extensions?.Invoke(definition);
    }

    public void AddPayloadEntityUpdateFeature<TImplementation, TUpdatePayload>(
        Action<FeatureDefinition>? extensions = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
    {
        var key = DddNameConstants.PayloadUpdateFeature<TUpdatePayload>();
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition
            .AddService<TUseCase, IUpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload>>(declarationPlace, ServiceLifetime)
            .AddService<TImplementation, IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>>(declarationPlace, ServiceLifetime);

        var decoratorDefinition = ThrowOnTransaction
            ? DecoratorDefinition.Create<TransactionThrowingUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>,
                IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>>()
            : DecoratorDefinition.Create<TransactionUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TUpdatePayload>,
                IUpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload>>();

        definition.Decorators.Add(decoratorDefinition);

        extensions?.Invoke(definition);
    }

    public void OverwriteEntityRemover<TInterface, TImplementation>(
        Action<FeatureDefinition>? extensions = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TInterface : class, IEntityRemover<TIdentifier, TEntity>
    where TImplementation : class, TInterface
    {
        var key = DddNameConstants.EntityRemover;
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition
            .AddService<TImplementation, TInterface>(declarationPlace, ServiceLifetime);

        if (ThrowOnTransaction)
        {
            definition.Decorate<TransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>, IEntityRemover<TIdentifier, TEntity>>();
        }
        else
        {
            definition.Decorate<TransactionRemoveEntityUseCaseDecorator<TTag, TIdentifier, TEntity>, IRemoveEntityUseCase<TEntity>>();
            definition.Decorate<TransactionRemoveEntityUseCaseDecorator<TTag, TIdentifier, TEntity>, IRemoveEntityUseCase<TIdentifier, TEntity>>();
        }

        extensions?.Invoke(definition);
    }

    public void AddGetOrCreateFeature<TInterface, TImplementation, TCreatePayload>(
        Action<FeatureDefinition>? extensions = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TInterface : class, IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
    where TImplementation : class, TInterface
    {
        var key = DddNameConstants.GetOrCreate;
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition
            .AddService<TImplementation, TInterface>(declarationPlace, ServiceLifetime)
            ;

        var decorator = ThrowOnTransaction
            ? DecoratorDefinition.Create<TransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>,
                IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>>()
            : DecoratorDefinition.Create<TransactionGetOrCreateEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TCreatePayload>,
                IGetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload>>();

        definition.Decorators.Add(decorator);

        extensions?.Invoke(definition);
    }

    // public void OverwriteIdentifierReader<TImplementation, TUseCase>(
    //     Action<FeatureDefinition>? extensions = null,
    //     [CallerFilePath] string filePath = "",
    //     [CallerLineNumber] int lineNumber = 0
    // )
    // where TImplementation : class, IEntityReader<TIdentifier, TEntity>
    // where TUseCase : class, IGetEntityUseCase<TIdentifier, TEntity>
    // {
    //     var key = DddNameConstants.IdentifierReader;
    //     var declarationPlace = new DeclarationPlace(filePath, lineNumber);
    //
    //     var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);
    //
    //     definition
    //         .AddService<TUseCase, IGetEntityUseCase<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime)
    //         .AddService<TImplementation, IEntityReader<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime);
    //
    //     extensions?.Invoke(definition);
    // }
    //
    // public void OverwriteEntityReader<TImplementation, TUseCase>(
    //     Action<FeatureDefinition>? extensions = null,
    //     [CallerFilePath] string filePath = "",
    //     [CallerLineNumber] int lineNumber = 0
    // )
    // where TImplementation : class, IAllEntityReader<TIdentifier, TEntity>
    // where TUseCase : class, IGetAllEntityUseCase<TIdentifier, TEntity>
    // {
    //     var key = DddNameConstants.EntityReader;
    //     var declarationPlace = new DeclarationPlace(filePath, lineNumber);
    //
    //     var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);
    //
    //     definition
    //         .AddService<TUseCase, IGetAllEntityUseCase<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime)
    //         .AddService<TImplementation, IAllEntityReader<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime);
    //
    //     extensions?.Invoke(definition);
    // }
}
