using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Decorators;
using Ukinee.Ddd.DependencyInjection.Utils;

namespace Ukinee.Ddd.Common.Dsl;

public class DddBuilder<TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct
{
    public DddBuilder(DddDefinition<TIdentifier, TEntity> feature, ServiceLifetime serviceLifetime, bool throwOnTransaction)
    {
        Feature = feature;
        ServiceLifetime = serviceLifetime;
        ThrowOnTransaction = throwOnTransaction;
    }

    public ServiceLifetime ServiceLifetime { get; }
    public bool ThrowOnTransaction { get; }
    public DddDefinition<TIdentifier, TEntity> Feature { get; }

    public DddBuilder<TTag, TIdentifier, TEntity> AddEntityCreateFeature<TImplementation, TPayload, TUseCase>(IEnumerable<ServiceDescriptor> extensions)
    where TImplementation : class, IEntityCreator<TEntity, TPayload>
    where TUseCase : class, ICreateEntityUseCase<TEntity, TPayload>
    {
        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Service<IEntityCreator<TEntity, TPayload>, TImplementation>(ServiceLifetime),
            ..PayloadHelper.Service<ICreateEntityUseCase<TEntity, TPayload>, TUseCase>(ServiceLifetime),
            ..extensions,
        ];

        Feature.EntityCreator.AddRange(descriptors);

        if (ThrowOnTransaction)
        {
            ServiceDescriptorDecorators.Decorate<IEntityCreator<TEntity, TPayload>, TransactionThrowingEntityCreatorDecorator<TEntity, TPayload>>(Feature.EntityCreator);
        }
        else
        {
            ServiceDescriptorDecorators
                .Decorate<ICreateEntityUseCase<TEntity, TPayload>, TransactionCreateEntityUseCaseDecorator<TTag, TEntity, TPayload>>(Feature.EntityCreator);
        }

        return this;
    }

    public DddBuilder<TTag, TIdentifier, TEntity> AddPayloadEntityUpdateFeature<TImplementation, TUpdatePayload, TUseCase>(IEnumerable<ServiceDescriptor> extensions)
    where TImplementation : class, IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
    where TUseCase : class, IUpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload>
    {
        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Service<IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>, TImplementation>(ServiceLifetime),
            ..PayloadHelper.Service<IUpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload>, TUseCase>(ServiceLifetime),
            ..extensions,
        ];

        Feature.PayloadEntityUpdaters.AddRange(descriptors);

        if (ThrowOnTransaction)
        {
            ServiceDescriptorDecorators
                .Decorate<IEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>, TransactionThrowingUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>>(
                    Feature.PayloadEntityUpdaters
                );
        }
        else
        {
            ServiceDescriptorDecorators
                .Decorate<IUpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload>,
                    TransactionUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TUpdatePayload>>(Feature.PayloadEntityUpdaters);
        }

        return this;
    }

    public DddBuilder<TTag, TIdentifier, TEntity> OverwriteEntityRemover<TImplementation, TUseCase>()
    where TImplementation : class, IEntityRemover<TIdentifier, TEntity>
    where TUseCase : class, IRemoveEntityUseCase<TIdentifier, TEntity>
    {
        Feature.EntityRemover.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Service<IRemoveEntityUseCase<TEntity>, TUseCase>(ServiceLifetime),
            ..PayloadHelper.Service<IRemoveEntityUseCase<TIdentifier, TEntity>, TUseCase>(ServiceLifetime),
            ..PayloadHelper.Service<IEntityRemover<TIdentifier, TEntity>, TImplementation>(ServiceLifetime),
        ];

        Feature.EntityRemover.AddRange(descriptors);

        if (ThrowOnTransaction)
        {
            ServiceDescriptorDecorators.Decorate<IEntityRemover<TIdentifier, TEntity>, TransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>>(
                Feature.EntityRemover
            );
        }
        else
        {
            ServiceDescriptorDecorators.Decorate<IRemoveEntityUseCase<TEntity>, TransactionRemoveEntityUseCaseDecorator<TTag, TIdentifier, TEntity>>(
                Feature.EntityRemover
            );

            ServiceDescriptorDecorators.Decorate<IRemoveEntityUseCase<TIdentifier, TEntity>, TransactionRemoveEntityUseCaseDecorator<TTag, TIdentifier, TEntity>>(
                Feature.EntityRemover
            );
        }

        return this;
    }

    public DddBuilder<TTag, TIdentifier, TEntity> OverwriteIdentifierReader<TImplementation, TUseCase>()
    where TImplementation : class, IEntityReader<TIdentifier, TEntity>
    where TUseCase : class, IGetEntityUseCase<TIdentifier, TEntity>
    {
        Feature.IdentifierReader.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Service<IGetEntityUseCase<TIdentifier, TEntity>, TUseCase>(ServiceLifetime),
            ..PayloadHelper.Service<IEntityReader<TIdentifier, TEntity>, TImplementation>(ServiceLifetime),
        ];

        Feature.IdentifierReader.AddRange(descriptors);

        return this;
    }

    public DddBuilder<TTag, TIdentifier, TEntity> OverwriteEntityReader<TImplementation, TUseCase>(params IEnumerable<ServiceDescriptor> extensions)
    where TImplementation : class, IAllEntityReader<TIdentifier, TEntity>
    where TUseCase : class, IGetAllEntityUseCase<TIdentifier, TEntity>
    {
        Feature.EntityReader.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Service<IGetAllEntityUseCase<TIdentifier, TEntity>, TUseCase>(ServiceLifetime),
            ..PayloadHelper.Service<IAllEntityReader<TIdentifier, TEntity>, TImplementation>(ServiceLifetime),
            ..extensions,
        ];

        Feature.EntityReader.AddRange(descriptors);

        return this;
    }

    public DddBuilder<TTag, TIdentifier, TEntity> SetGetOrCreateFeature<TImplementation, TCreatePayload, TUseCase>(params IEnumerable<ServiceDescriptor> extensions)
    where TImplementation : class, IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
    where TUseCase : class, IGetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload>
    {
        Feature.GetOrCreate.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [
            ..PayloadHelper.Service<IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>, TImplementation>(ServiceLifetime),
            ..PayloadHelper.Service<IGetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload>, TUseCase>(ServiceLifetime),
            ..extensions
        ];

        Feature.GetOrCreate.AddRange(descriptors);

        if (ThrowOnTransaction)
        {
            ServiceDescriptorDecorators.Decorate<IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
                TransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>>(Feature.GetOrCreate);
        }
        else
        {
            ServiceDescriptorDecorators.Decorate<IGetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload>,
                TransactionGetOrCreateEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TCreatePayload>>(Feature.GetOrCreate);
        }

        return this;
    }
}
