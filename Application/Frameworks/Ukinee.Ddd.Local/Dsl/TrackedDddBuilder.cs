using System.Runtime.CompilerServices;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Ddd.Local.PayloadValidation;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;
using Ukinee.Ddd.Local.UseCaseServices.Decorators;

namespace Ukinee.Ddd.Local.Dsl;

public class TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> :
    DddBuilder<TTag, TIdentifier, TEntity>,
    ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
{
    public TrackedDddBuilder(DddDefinition<TIdentifier, TEntity> featureAggregate, ServiceLifetime serviceLifetime, bool throwOnTransaction) : base(
        featureAggregate,
        serviceLifetime,
        throwOnTransaction
    ) { }

    TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
        .SetAccessExpressionProvider<TImplementation>(
            string filePath,
            int lineNumber
        )
    {
        var key = DddNameConstants.AccessValidator;
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition.AddService<
            TImplementation,
            IEntityAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityReadAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity>,
            IEntityCreateAccessExpressionProvider<TIdentifier, TEntity>
        >(declarationPlace, ServiceLifetime);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> OverwriteRepository<TRepository>(
        ServiceLifetime? lifetime = null,
        Action<FeatureDefinition>? extensions = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TRepository : class, IEditableTrackedRepository<TIdentifier, TEntity>
    {
        var key = DddNameConstants.Repository;
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TRepository,
            IEditableTrackedRepository<TIdentifier, TEntity>,
            ITrackedRepository<TIdentifier, TEntity>
        >(declarationPlace, lifetime.Value);

        extensions?.Invoke(definition);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddAsyncCreateFeature<TCreatePayload, TFactory>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TFactory : class, IEntityAsyncCreateFactory<TCreatePayload, TEntity>
    {
        return AddAsyncCreateFeature<TCreatePayload, PassingPayloadValidator<TCreatePayload>, TFactory>(filePath, lineNumber);
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddAsyncCreateFeature<TCreatePayload, TValidator, TFactory>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TValidator : class, IValidator<IEnumerable<TCreatePayload>>
    where TFactory : class, IEntityAsyncCreateFactory<TCreatePayload, TEntity>
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        AddEntityCreateFeature<AsyncFactoryTrackedEntityCreator<TIdentifier, TEntity, TCreatePayload>, TCreatePayload, CreateEntityUseCase<TEntity, TCreatePayload>>(
            definition => definition
                .AddService<TFactory, IEntityAsyncCreateFactory<TCreatePayload, TEntity>>(declarationPlace, ServiceLifetime)
                .AddService<TValidator, IValidator<IEnumerable<TCreatePayload>>>(declarationPlace, ServiceLifetime),
            filePath,
            lineNumber
        );

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddCreateFeature<TCreatePayload, TValidator, TFactory>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TValidator : class, IValidator<IEnumerable<TCreatePayload>>
    where TFactory : class, ICreateEntityFactory<TCreatePayload, TEntity>
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        AddEntityCreateFeature<FactoryTrackedEntityCreator<TIdentifier, TEntity, TCreatePayload>, TCreatePayload, CreateEntityUseCase<TEntity, TCreatePayload>>(
            definition => definition
                .AddService<TFactory, ICreateEntityFactory<TCreatePayload, TEntity>>(declarationPlace, ServiceLifetime)
                .AddService<TValidator, IValidator<IEnumerable<TCreatePayload>>>(declarationPlace, ServiceLifetime),
            filePath,
            lineNumber
        );

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddCreateFeature<TCreatePayload, TFactory>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TFactory : class, ICreateEntityFactory<TCreatePayload, TEntity>
    {
        AddCreateFeature<TCreatePayload, PassingPayloadValidator<TCreatePayload>, TFactory>(filePath, lineNumber);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddUpdateFeature<TUpdatePayload, TValidator, TFactory>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TValidator : class, IValidator<IEnumerable<TUpdatePayload>>
    where TFactory : class, IUpdateEntityFactory<TUpdatePayload, TEntity>
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        AddPayloadEntityUpdateFeature<TrackedEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>, TUpdatePayload,
            UpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload>>(
            definition => definition
                .AddService<TFactory, IUpdateEntityFactory<TUpdatePayload, TEntity>>(declarationPlace, ServiceLifetime)
                .AddService<TValidator, IValidator<IEnumerable<TUpdatePayload>>>(declarationPlace, ServiceLifetime),
            filePath,
            lineNumber
        );

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddUpdateFeature<TUpdatePayload, TFactory>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TFactory : class, IUpdateEntityFactory<TUpdatePayload, TEntity>
    {
        AddUpdateFeature<TUpdatePayload, PassingPayloadValidator<TUpdatePayload>, TFactory>(filePath, lineNumber);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddGetOrCreateFeature<TCreatePayload>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        AddGetOrCreateFeature<
            TrackedEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
            TCreatePayload,
            GetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload>
        >(null, filePath, lineNumber);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> OverwriteDeltaEntityUpdater<TImplementation, TUseCase>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ILocalEntityDeltaUpdater<TIdentifier, TEntity>
    where TUseCase : class, IDeltaUpdateEntityUseCase<TIdentifier, TEntity>
    {
        var key = DddNameConstants.DeltaEntityUpdater;
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition
            .AddService<TImplementation, ILocalEntityDeltaUpdater<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime)
            .AddService<TUseCase, IDeltaUpdateEntityUseCase<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime);

        var decorator = ThrowOnTransaction
            ? DecoratorDefinition.Create<TransactionThrowingEntityDeltaUpdaterDecorator<TIdentifier, TEntity>, ILocalEntityDeltaUpdater<TIdentifier, TEntity>>()
            : DecoratorDefinition.Create<TransactionDeltaUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity>, IDeltaUpdateEntityUseCase<TIdentifier, TEntity>>();

        definition.Decorators.Add(decorator);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> OverwriteLocalReader<TImplementation>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ILocalReader<TIdentifier, TEntity>
    {
        var key = DddNameConstants.LocalReader;
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition.AddService<
            TImplementation,
            ILocalReader<TIdentifier, TEntity>,
            ILocalEntityReader<TIdentifier, TEntity>,
            ILocalAllEntityReader<TIdentifier, TEntity>,
            ILocalSpecificationReader<TIdentifier, TEntity>
        >(declarationPlace, ServiceLifetime);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetEntityTagger<TImplementation>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityAccessTagger<TIdentifier, TEntity>
    {
        var key = DddNameConstants.EntityTagger;
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        definition.AddService<TImplementation, IEntityAccessTagger<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime);

        return this;
    }
}

public interface ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
{
    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessExpressionProvider<TImplementation>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityAccessExpressionProvider<TIdentifier, TEntity>;
}
