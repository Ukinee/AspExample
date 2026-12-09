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
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Extensions;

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
where TDefinition : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
{
    private readonly bool _throwOnTransaction;

    public LocalStorageDddBuilder(
        TDefinition definition,
        DddDefinition<TIdentifier, TEntity> featureAggregate,
        ServiceLifetime serviceLifetime,
        bool throwOnTransaction
    ) : base(
        definition,
        featureAggregate,
        throwOnTransaction,
        serviceLifetime
    )
    {
        _throwOnTransaction = throwOnTransaction;
    }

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

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TImplementation,
            IEntityAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityReadAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityCreateAccessExpressionProvider<TIdentifier, TEntity>
        >(declarationPlace, lifetime.Value);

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
        var key = DddConstants.Repository;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TRepository,
            IEditableLocalRepository<TIdentifier, TEntity>,
            ILocalRepository<TIdentifier, TEntity>
        >(declarationPlace, lifetime.Value);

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
        var key = DddConstants.Repository;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TRepository,
            ILocalRepository<TIdentifier, TEntity>
        >(declarationPlace, lifetime.Value);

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
        methodName ??= nameof(AddCreateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        AddEntityCreateFeature<ILocalEntityCreator<TEntity, TCreatePayload>, FactoryTrackedEntityCreator<TIdentifier, TEntity, TCreatePayload>, TCreatePayload>(
            definition =>
            {
                definition
                    .AddService<TFactory, ICreateEntityFactory<TCreatePayload, TEntity>>(declarationPlace, ServiceLifetime)
                    .AddService<TValidator, IValidator<IEnumerable<TCreatePayload>>>(declarationPlace, ServiceLifetime);

                if (_throwOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>,
                        ILocalEntityCreator<TEntity, TCreatePayload>
                    >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);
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
        methodName ??= nameof(AddAsyncCreateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        AddEntityCreateFeature<ILocalEntityCreator<TEntity, TCreatePayload>, AsyncFactoryTrackedEntityCreator<TIdentifier, TEntity, TCreatePayload>, TCreatePayload>(
            definition =>
            {
                definition
                    .AddService<TFactory, IEntityAsyncCreateFactory<TCreatePayload, TEntity>>(declarationPlace, ServiceLifetime)
                    .AddService<TValidator, IValidator<IEnumerable<TCreatePayload>>>(declarationPlace, ServiceLifetime);

                if (_throwOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>,
                        ILocalEntityCreator<TEntity, TCreatePayload>
                    >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);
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
        methodName ??= nameof(AddUpdateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        AddPayloadEntityUpdateFeature<
            ILocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>,
            LocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>,
            TUpdatePayload
        >(
            definition =>
            {
                definition
                    .AddService<TFactory, IUpdateEntityFactory<TUpdatePayload, TEntity>>(declarationPlace, ServiceLifetime)
                    .AddService<TValidator, IValidator<IEnumerable<TUpdatePayload>>>(declarationPlace, ServiceLifetime);

                if (_throwOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingPayloadUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>,
                        ILocalEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
                    >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);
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

    public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddEnsureExistsFeature<TCreatePayload>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        AddEnsureExistsFeature<
            ILocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
            TrackedEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
            TCreatePayload
        >(
            definition =>
            {
                if (_throwOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>,
                        ILocalEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
                    >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);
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

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        lifetime ??= ServiceLifetime;

        definition
            .AddService<TImplementation, ILocalEntityDeltaUpdater<TIdentifier, TEntity>>(declarationPlace, lifetime.Value)
            .AddService<TUseCase, ILocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>>(declarationPlace, lifetime.Value);

        var decorator = _throwOnTransaction
            ? DecoratorDefinition.Create<TransactionThrowingEntityDeltaUpdaterDecorator<TIdentifier, TEntity>, ILocalEntityDeltaUpdater<TIdentifier, TEntity>>(
                declarationPlace,
                DddConstants.TransactionDecoratorsOrderByWeight
            )
            : DecoratorDefinition
                .Create<TransactionLocalDeltaUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity>, ILocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>>(
                    declarationPlace,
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
        var key = DddConstants.Reader;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TImplementation,
            ILocalReader<TIdentifier, TEntity>,
            ILocalEntityReader<TIdentifier, TEntity>,
            ILocalAllEntityReader<TIdentifier, TEntity>,
            ILocalSpecificationReader<TIdentifier, TEntity>
        >(declarationPlace, lifetime.Value);

        var sotDefinition = ModuleNode.ReadAggregate.GetOrCreate(key, declarationPlace);

        sotDefinition.AddService<
            TImplementation,
            IEntityReader<TIdentifier, TEntity>,
            IAllEntityReader<TIdentifier, TEntity>
        >(declarationPlace, lifetime.Value);

        sotDefinition.AddService<
            GetEntityUseCase<TIdentifier, TEntity>,
            IGetEntityUseCase<TIdentifier, TEntity>,
            IGetAllEntityUseCase<TIdentifier, TEntity>
        >(declarationPlace, lifetime.Value);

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

        OverwriteEntityRemover<
            ILocalEntityRemover<TIdentifier, TEntity>,
            TImplementation
        >(
            definition =>
            {
                if (_throwOnTransaction)
                    definition.Decorate<
                        LocalTransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>,
                        ILocalEntityRemover<TIdentifier, TEntity>
                    >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);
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

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        lifetime ??= ServiceLifetime;

        definition.AddService<TImplementation, IEntityAccessTagger<TIdentifier, TEntity>>(declarationPlace, lifetime.Value);

        return this;
    }
}

public interface ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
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
