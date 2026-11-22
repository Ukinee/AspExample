using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Utils;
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
where TIdentifier : struct
where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
{
    public TrackedDddBuilder(DddDefinition<TIdentifier, TEntity> feature, ServiceLifetime serviceLifetime, bool throwOnTransaction) : base(
        feature,
        serviceLifetime,
        throwOnTransaction
    ) { }

    TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>.
        SetAccessExpressionProvider<TImplementation>(Func<IServiceProvider, TImplementation> factory, params IEnumerable<ServiceDescriptor> extensions)
    {
        IEnumerable<ServiceDescriptor> descriptors = [
            ..extensions,
            ServiceDescriptor.Singleton<TImplementation, TImplementation>(factory.Invoke),
            ServiceDescriptor.Singleton<IEntityAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceDescriptor.Singleton<IEntityReadAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceDescriptor.Singleton<IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceDescriptor.Singleton<IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceDescriptor.Singleton<IEntityCreateAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
        ];

        Feature.AccessValidator.AddRange(descriptors);

        return this;
    }

    TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
        .SetAccessExpressionProvider<TImplementation>(params IEnumerable<ServiceDescriptor> extensions)
    {
        IEnumerable<ServiceDescriptor> descriptors = [
            ..extensions,
            ServiceDescriptor.Singleton<TImplementation, TImplementation>(),
            ServiceDescriptor.Singleton<IEntityAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceDescriptor.Singleton<IEntityReadAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceDescriptor.Singleton<IEntityUpdateAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceDescriptor.Singleton<IEntityDeleteAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceDescriptor.Singleton<IEntityCreateAccessExpressionProvider<TIdentifier, TEntity>, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
        ];

        Feature.AccessValidator.AddRange(descriptors);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> OverwriteRepository<TRepository>(ServiceLifetime? lifetime = null, params IEnumerable<ServiceDescriptor> extensions)
    where TRepository : class, IEditableTrackedRepository<TIdentifier, TEntity>
    {
        Feature.Repository.Clear();

        lifetime ??= ServiceLifetime;

        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Service<IEditableTrackedRepository<TIdentifier, TEntity>, TRepository>(lifetime.Value),
            ..PayloadHelper.Service<ITrackedRepository<TIdentifier, TEntity>, TRepository>(lifetime.Value),
            ..extensions,
        ];

        Feature.Repository.AddRange(descriptors);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddAsyncCreateFeature<TCreatePayload, TFactory>()
    where TFactory : class, IEntityAsyncCreateFactory<TCreatePayload, TEntity>
    {
        AddAsyncCreateFeature<TCreatePayload, PassingPayloadValidator<TCreatePayload>, TFactory>();

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddAsyncCreateFeature<TCreatePayload, TValidator, TFactory>()
    where TValidator : class, IValidator<IEnumerable<TCreatePayload>>
    where TFactory : class, IEntityAsyncCreateFactory<TCreatePayload, TEntity>
    {
        IEnumerable<ServiceDescriptor> extensions = [
            ..PayloadHelper.Service<IEntityAsyncCreateFactory<TCreatePayload, TEntity>, TFactory>(ServiceLifetime),
            ..PayloadHelper.Service<IValidator<IEnumerable<TCreatePayload>>, TValidator>(ServiceLifetime),
        ];

        AddEntityCreateFeature<AsyncFactoryTrackedEntityCreator<TIdentifier, TEntity, TCreatePayload>, TCreatePayload, CreateEntityUseCase<TEntity, TCreatePayload>>(
            extensions
        );

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddCreateFeature<TCreatePayload, TValidator, TFactory>()
    where TValidator : class, IValidator<IEnumerable<TCreatePayload>>
    where TFactory : class, ICreateEntityFactory<TCreatePayload, TEntity>
    {
        IEnumerable<ServiceDescriptor> extensions = [
            ..PayloadHelper.Service<ICreateEntityFactory<TCreatePayload, TEntity>, TFactory>(ServiceLifetime),
            ..PayloadHelper.Service<IValidator<IEnumerable<TCreatePayload>>, TValidator>(ServiceLifetime),
        ];

        AddEntityCreateFeature<FactoryTrackedEntityCreator<TIdentifier, TEntity, TCreatePayload>, TCreatePayload, CreateEntityUseCase<TEntity, TCreatePayload>>(
            extensions
        );

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddCreateFeature<TCreatePayload, TFactory>()
    where TFactory : class, ICreateEntityFactory<TCreatePayload, TEntity>
    {
        AddCreateFeature<TCreatePayload, PassingPayloadValidator<TCreatePayload>, TFactory>();

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddUpdateFeature<TUpdatePayload, TValidator, TFactory>()
    where TValidator : class, IValidator<IEnumerable<TUpdatePayload>>
    where TFactory : class, IUpdateEntityFactory<TUpdatePayload, TEntity>
    {
        IEnumerable<ServiceDescriptor> extensions = [
            ..PayloadHelper.Service<IUpdateEntityFactory<TUpdatePayload, TEntity>, TFactory>(ServiceLifetime),
            ..PayloadHelper.Service<IValidator<IEnumerable<TUpdatePayload>>, TValidator>(ServiceLifetime),
        ];

        AddPayloadEntityUpdateFeature<TrackedEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>, TUpdatePayload,
            UpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload>>(extensions);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AddUpdateFeature<TUpdatePayload, TFactory>()
    where TFactory : class, IUpdateEntityFactory<TUpdatePayload, TEntity>
    {
        AddUpdateFeature<TUpdatePayload, PassingPayloadValidator<TUpdatePayload>, TFactory>();

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetGetOrCreateFeature<TCreatePayload>()
    {
        SetGetOrCreateFeature<
            TrackedEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
            TCreatePayload,
            GetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload>
        >();

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> OverwriteDeltaEntityUpdater<TImplementation, TUseCase>()
    where TImplementation : class, ILocalEntityDeltaUpdater<TIdentifier, TEntity>
    where TUseCase : class, IDeltaUpdateEntityUseCase<TIdentifier, TEntity>
    {
        Feature.DeltaEntityUpdater.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Service<IDeltaUpdateEntityUseCase<TIdentifier, TEntity>, TUseCase>(ServiceLifetime),
            ..PayloadHelper.Service<ILocalEntityDeltaUpdater<TIdentifier, TEntity>, TImplementation>(ServiceLifetime),
        ];

        Feature.DeltaEntityUpdater.AddRange(descriptors);

        if (ThrowOnTransaction)
        {
            ServiceDescriptorDecorators.Decorate<ILocalEntityDeltaUpdater<TIdentifier, TEntity>, TransactionThrowingEntityDeltaUpdaterDecorator<TIdentifier, TEntity>>(
                Feature.DeltaEntityUpdater
            );
        }
        else
        {
            ServiceDescriptorDecorators
                .Decorate<IDeltaUpdateEntityUseCase<TIdentifier, TEntity>, TransactionDeltaUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity>>(
                    Feature.DeltaEntityUpdater
                );
        }

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> OverwriteSpecificationReader<TImplementation>()
    where TImplementation : class, ILocalSpecificationReader<TIdentifier, TEntity>
    {
        Feature.SpecificationReader.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Service<ILocalSpecificationReader<TIdentifier, TEntity>, TImplementation>(ServiceLifetime),];

        Feature.SpecificationReader.AddRange(descriptors);

        return this;
    }

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> OverwriteTrackedReader<T>()
    where T : class, ILocalReader<TIdentifier, TEntity>
    {
        Feature.TrackedReader.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Service<ILocalReader<TIdentifier, TEntity>, T>(ServiceLifetime),];

        Feature.TrackedReader.AddRange(descriptors);

        return this;
    }
    
    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetEntityTagger<TTagger>()
    where TTagger : class, IEntityAccessTagger<TIdentifier, TEntity>
    {
        Feature.EntityTagger.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Service<IEntityAccessTagger<TIdentifier, TEntity>, TTagger>(ServiceLifetime.Singleton),];

        Feature.EntityTagger.AddRange(descriptors);

        return this;
    }
}

public interface ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct
where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
{
    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessExpressionProvider<TImplementation>(Func<IServiceProvider, TImplementation> factory, params IEnumerable<ServiceDescriptor> extensions)
    where TImplementation : class, IEntityAccessExpressionProvider<TIdentifier, TEntity>;

    public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessExpressionProvider<TImplementation>(params IEnumerable<ServiceDescriptor> extensions)
    where TImplementation : class, IEntityAccessExpressionProvider<TIdentifier, TEntity>;
}
