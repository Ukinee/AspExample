using System;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.GatewayServices;
using Ukinee.Ddd.Common.Transport.HttpClient.UseCaseServicesAdapters;
using Ukinee.Ddd.Common.Transport.HttpClient.UseCaseServicesAdapters.Decorators;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl;

public class ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> : DddBuilder<TTag, TIdentifier, TEntity>,
    IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
{
    public ApiTransportDddBuilder(
        ApiTransportEntityModule<TTag, TIdentifier, TEntity> module,
        DddDefinition<TIdentifier, TEntity> feature,
        ServiceLifetime serviceLifetime,
        string featureKey
    ) : base(module, feature, true, serviceLifetime, featureKey) { }

    ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>.WithMapper<TImplementation>(
        string? methodName,
        string filePath,
        int lineNumber
    )
    {
        methodName ??= nameof(IMapServiceRegisterer<,,,>.WithMapper);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = FeatureAggregate.GetOrCreate(DslConstants.Core.Transport.MapService, declarationContext);

        feature.AddService<TImplementation, IMapService<TResponse, TEntity>>(declarationContext, ServiceLifetime);

        return this;
    }

    public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> AddCreateFeature<TCreatePayload>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TCreatePayload : ITransportPayload
    {
        methodName ??= nameof(AddCreateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        AddEntityCreateFeature<
            ITransportEntityCreator<TEntity, TCreatePayload>,
            ExternalGatewayPayloadCreateAdapter<TIdentifier, TEntity, TCreatePayload, TResponse>,
            TCreatePayload
        >(
            definition =>
            {
                definition.Decorate<
                    TransportTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>,
                    ITransportEntityCreator<TEntity, TCreatePayload>
                >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);

                definition.AddService<
                    HttpGatewayCreator<TTag, TIdentifier, TCreatePayload, TEntity, TResponse>,
                    IExternalGatewayCreator<TIdentifier, TCreatePayload, TResponse>
                >(declarationContext, ServiceLifetime);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> AddUpdateFeature<TUpdatePayload>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TUpdatePayload : ITransportPayload
    {
        methodName ??= nameof(AddUpdateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        AddPayloadEntityUpdateFeature<
            ITransportEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>,
            ExternalGatewayPayloadUpdaterAdapter<TIdentifier, TUpdatePayload, TEntity, TResponse>,
            TUpdatePayload
        >(
            definition =>
            {
                definition.Decorate<
                    TransportTransactionThrowingPayloadUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>,
                    ITransportEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
                >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);

                definition.AddService<
                    HttpGatewayUpdater<TTag, TIdentifier, TUpdatePayload, TEntity, TResponse>,
                    IExternalGatewayUpdater<TIdentifier, TUpdatePayload, TResponse>
                >(declarationContext, ServiceLifetime);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> AddEnsureExistsFeature<TCreatePayload>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TCreatePayload : ITransportPayload
    {
        methodName ??= nameof(AddEnsureExistsFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        AddEnsureExistsFeature<
            ITransportEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
            ExternalGatewayPayloadEnsureExistsAdapter<TIdentifier, TEntity, TCreatePayload, TResponse>,
            TCreatePayload
        >(
            definition =>
            {
                definition.Decorate<
                    TransportTransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>,
                    ITransportEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
                >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);

                definition.AddService<
                    HttpGatewayCreator<TTag, TIdentifier, TCreatePayload, TEntity, TResponse>,
                    IExternalGatewayEnsureExistsCreator<TIdentifier, TCreatePayload, TResponse>
                >(declarationContext, ServiceLifetime);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> SetRemoteReader<TImplementation>(
        ServiceLifetime? lifetime = null,
        Action<ServiceFeatureDefinition>? extension = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ITransportReader<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetRemoteReader);
        var key = DslConstants.Core.Storage.Ddd.Reader;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TImplementation,
            ITransportEntityReader<TIdentifier, TEntity>,
            ITransportAllEntityReader<TIdentifier, TEntity>,
            ITransportReader<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        var sotDefinition = ModuleNode.ReadServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<
            ITransportEntityReader<TIdentifier, TEntity>,
            IEntityReader<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        sotDefinition.AddServiceReference<
            ITransportAllEntityReader<TIdentifier, TEntity>,
            IAllEntityReader<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        sotDefinition.AddService<
            GetEntityUseCase<TIdentifier, TEntity>,
            IGetEntityUseCase<TIdentifier, TEntity>,
            IGetAllEntityUseCase<TIdentifier, TEntity>
        >(declarationContext, lifetime.Value);

        extension?.Invoke(definition);

        return this;
    }

    public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> SetRemover<TImplementation>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ITransportEntityRemover<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetRemover);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(FeatureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        OverwriteEntityRemover<
            ITransportEntityRemover<TIdentifier, TEntity>,
            TImplementation
        >(
            definition =>
            {
                definition.Decorate<
                    TransportTransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>,
                    ITransportEntityRemover<TIdentifier, TEntity>
                >(declarationContext, DddConstants.TransactionDecoratorsOrderByWeight);

                definition.AddService<
                    HttpGatewayRemover<TTag, TIdentifier, TEntity>,
                    IExternalGatewayRemover<TIdentifier>
                >(declarationContext, ServiceLifetime);
            },
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }
}

public interface IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
{
    public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> WithMapper<TImplementation>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IMapService<TResponse, TEntity>;
}
