using System.Diagnostics;
using System.Runtime.CompilerServices;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Storage.PayloadValidation;
using Ukinee.Ddd.Common.Storage.UseCases;
using Ukinee.Ddd.Common.Storage.UseCaseServices;
using Ukinee.Ddd.Common.Storage.UseCaseServices.Decorators;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Ddd.Common.Storage.Dsl;

public static class LocalDddConstants
{
    public const string EntityTagger = "LocalStorage.EntityTagger";
    public const string AccessValidator = "LocalStorage.AccessValidator";
    public const string DeltaEntityUpdater = "LocalStorage.DeltaEntityUpdater";
}

public class LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> :
    DddBuilder<TTag, TIdentifier, TEntity>,
    ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalEntityModule<TTag, TIdentifier, TEntity>
{
    public LocalStorageDddBuilder(
        TDefinition definition,
        DddDefinition<TIdentifier, TEntity> featureAggregate,
        ServiceLifetime serviceLifetime,
        bool throwOnTransaction,
        string featureKey
    ) : base(
        definition,
        featureAggregate,
        throwOnTransaction,
        serviceLifetime,
        featureKey
    ) { }

    LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
        .SetAccessExpressionProvider<TImplementation>(
            ServiceLifetime? lifetime,
            Action<ServiceFeatureDefinition>? extensions,
            string? methodName,
            string filePath,
            int lineNumber
        )
    {
        methodName ??= nameof(ILocalDddIdentifierAccessValidatorBuilder<,,,>.SetAccessExpressionProvider);
        var key = LocalDddConstants.AccessValidator;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.Authorization.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TImplementation,
            IEntityAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityReadAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityCreateAccessExpressionProvider<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        extensions?.Invoke(definition);

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetRepository<TRepository>(
        ServiceLifetime? lifetime = null,
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TRepository : class, IEditableLocalRepository<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetRepository);
        var key = DslConstants.Core.Storage.Ddd.Repository;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TRepository,
            IEditableLocalRepository<TIdentifier, TEntity>,
            ILocalRepository<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        extensions?.Invoke(definition);

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetReadonlyRepository<TRepository>(
        ServiceLifetime? lifetime = null,
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TRepository : class, ILocalRepository<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetReadonlyRepository);
        var key = DslConstants.Core.Storage.Ddd.Repository;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TRepository,
            ILocalRepository<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        extensions?.Invoke(definition);

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddCreateFeature<TCreatePayload, TValidator, TFactory>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TValidator : class, IValidator<IEnumerable<TCreatePayload>>
    where TFactory : class, ICreateEntityFactory<TCreatePayload, TEntity>
    {
        Debug.Assert(DslConstants.Core.Storage.Hints.AddCreateFeature == nameof(AddCreateFeature));

        methodName ??= nameof(AddCreateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        AddEntityCreateFeature<ILocalEntityCreator<TEntity, TCreatePayload>, FactoryLocalEntityCreator<TIdentifier, TEntity, TCreatePayload>, TCreatePayload>(
            definition =>
            {
                definition
                    .AddService<TFactory, ICreateEntityFactory<TCreatePayload, TEntity>>(declarationContext, ServiceLifetime)
                    .AddService<TValidator, IValidator<IEnumerable<TCreatePayload>>>(declarationContext, ServiceLifetime);

                if (ThrowOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>,
                        ILocalEntityCreator<TEntity, TCreatePayload>
                    >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddCreateFeature<TCreatePayload, TFactory>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TFactory : class, ICreateEntityFactory<TCreatePayload, TEntity>
    {
        AddCreateFeature<TCreatePayload, PassingPayloadValidator<TCreatePayload>, TFactory>(methodName, filePath, lineNumber);

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddAsyncCreateFeature<TCreatePayload, TFactory>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        string? methodName = null
    )
    where TFactory : class, IEntityAsyncCreateFactory<TCreatePayload, TEntity>
    {
        return AddAsyncCreateFeature<TCreatePayload, PassingPayloadValidator<TCreatePayload>, TFactory>(methodName, filePath, lineNumber);
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddAsyncCreateFeature<TCreatePayload, TValidator, TFactory>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TValidator : class, IValidator<IEnumerable<TCreatePayload>>
    where TFactory : class, IEntityAsyncCreateFactory<TCreatePayload, TEntity>
    {
        Debug.Assert(DslConstants.Core.Storage.Hints.AddCreateFeature == nameof(AddCreateFeature));

        methodName ??= nameof(AddAsyncCreateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        AddEntityCreateFeature<ILocalEntityCreator<TEntity, TCreatePayload>, AsyncFactoryLocalEntityCreator<TIdentifier, TEntity, TCreatePayload>, TCreatePayload>(
            definition =>
            {
                definition
                    .AddService<TFactory, IEntityAsyncCreateFactory<TCreatePayload, TEntity>>(declarationContext, ServiceLifetime)
                    .AddService<TValidator, IValidator<IEnumerable<TCreatePayload>>>(declarationContext, ServiceLifetime);

                if (ThrowOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>,
                        ILocalEntityCreator<TEntity, TCreatePayload>
                    >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddUpdateFeature<TUpdatePayload, TValidator, TFactory>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TValidator : class, IValidator<IEnumerable<TUpdatePayload>>
    where TFactory : class, IUpdateEntityFactory<TUpdatePayload, TEntity>
    {
        Debug.Assert(DslConstants.Core.Storage.Hints.AddUpdateFeature == nameof(AddUpdateFeature));

        methodName ??= nameof(AddUpdateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        AddPayloadEntityUpdateFeature<
            ILocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>,
            LocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>,
            TUpdatePayload
        >(
            definition =>
            {
                definition
                    .AddService<TFactory, IUpdateEntityFactory<TUpdatePayload, TEntity>>(declarationContext, ServiceLifetime)
                    .AddService<TValidator, IValidator<IEnumerable<TUpdatePayload>>>(declarationContext, ServiceLifetime);

                if (ThrowOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingPayloadUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>,
                        ILocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
                    >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddUpdateFeature<TUpdatePayload, TFactory>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TFactory : class, IUpdateEntityFactory<TUpdatePayload, TEntity>
    {
        AddUpdateFeature<TUpdatePayload, PassingPayloadValidator<TUpdatePayload>, TFactory>(methodName, filePath, lineNumber);

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddEnsureExistsFeature<TCreatePayload, TIdentifierFactory>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TIdentifierFactory : class, IEntityEnsureExistsIdentifierFactory<TIdentifier, TEntity, TCreatePayload>
    {
        Debug.Assert(DslConstants.Core.Storage.Hints.AddEnsureExistsFeature == nameof(AddEnsureExistsFeature));
        methodName ??= nameof(AddEnsureExistsFeature);

        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        AddEnsureExistsFeature<
            ILocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
            LocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
            TCreatePayload
        >(
            definition =>
            {
                definition.AddService<
                    TIdentifierFactory,
                    IEntityEnsureExistsIdentifierFactory<TIdentifier, TEntity, TCreatePayload>
                >(declarationContext, ServiceLifetime);

                if (ThrowOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>,
                        ILocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
                    >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetDeltaUpdater<TImplementation, TUseCase>(
        ServiceLifetime? lifetime = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ILocalEntityDeltaUpdater<TIdentifier, TEntity>
    where TUseCase : class, ILocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetDeltaUpdater);
        var key = LocalDddConstants.DeltaEntityUpdater;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        lifetime ??= ServiceLifetime;

        definition
            .AddService<TImplementation, ILocalEntityDeltaUpdater<TIdentifier, TEntity>>(declarationContext, lifetime.Value)
            .AddService<TUseCase, ILocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>>(declarationContext, lifetime.Value);

        var decorator = ThrowOnTransaction
            ? DecoratorDefinition.Create<TransactionThrowingEntityDeltaUpdaterDecorator<TIdentifier, TEntity>, ILocalEntityDeltaUpdater<TIdentifier, TEntity>>(
                declarationContext,
                DddConstants.TransactionDecoratorsOrderByWeight
            )
            : DecoratorDefinition
                .Create<TransactionLocalDeltaUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity>, ILocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>>(
                    declarationContext,
                    DddConstants.TransactionDecoratorsOrderByWeight
                );

        definition.Decorators.Add(decorator);

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetLocalReader<TImplementation>(
        ServiceLifetime? lifetime = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ILocalReader<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetLocalReader);
        var key = DslConstants.Core.Storage.Ddd.Reader;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TImplementation,
            ILocalReader<TIdentifier, TEntity>,
            ILocalEntityReader<TIdentifier, TEntity>,
            ILocalAllEntityReader<TIdentifier, TEntity>,
            ILocalSpecificationReader<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        var sotDefinition = ModuleNode.ReadServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddService<
            TImplementation,
            IEntityReader<TIdentifier, TEntity>,
            IAllEntityReader<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        sotDefinition.AddService<
            GetEntityUseCase<TIdentifier, TEntity>,
            IGetEntityUseCase<TIdentifier, TEntity>,
            IGetAllEntityUseCase<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetRemover<TImplementation>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ILocalEntityRemover<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetRemover);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        OverwriteEntityRemover<
            ILocalEntityRemover<TIdentifier, TEntity>,
            TImplementation
        >(
            definition =>
            {
                if (ThrowOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>,
                        ILocalEntityRemover<TIdentifier, TEntity>
                    >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetEntityTagger<TImplementation>(
        ServiceLifetime? lifetime = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityAccessTagger<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetEntityTagger);
        var key = LocalDddConstants.EntityTagger;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        lifetime ??= ServiceLifetime;

        definition.AddService<TImplementation, IEntityAccessTagger<TIdentifier, TEntity>>(declarationContext, lifetime.Value);

        return this;
    }
}

public interface ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalEntityModule<TTag, TIdentifier, TEntity>
{
    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessExpressionProvider<TImplementation>(
        ServiceLifetime? lifetime = null,
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityAccessExpressionProvider<TIdentifier, TEntity>;
}
