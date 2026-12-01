using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.GatewayServices;
using Ukinee.Ddd.External.Api.UseCaseServicesAdapters;
using Ukinee.Ddd.External.Api.UseCaseServicesAdapters.Decorators;
using Ukinee.Ddd.External.Contracts;

namespace Ukinee.Ddd.External.Api.Dsl;

public class ApiDddConstants
{
    public const string MapService = "Api.MapService";
}

public class ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> : DddBuilder<TTag, TIdentifier, TEntity>,
    IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
{
    public ApiTransportDddBuilder(
        ApiTransportEntityModule<TTag, TIdentifier, TEntity> module,
        DddDefinition<TIdentifier, TEntity> feature,
        ServiceLifetime serviceLifetime
    ) : base(module, feature, true, serviceLifetime) { }

    ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>.WithMapper<TImplementation>(
        string? methodName,
        string filePath,
        int lineNumber
    )
    {
        methodName ??= nameof(IMapServiceRegisterer<,,,>.WithMapper);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var feature = FeatureAggregate.GetOrCreate(ApiDddConstants.MapService, declarationPlace);

        feature.AddService<TImplementation, IMapService<TResponse, TEntity>>(declarationPlace, ServiceLifetime);

        return this;
    }

    public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> AddCreateFeature<TCreatePayload>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(AddCreateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        AddEntityCreateFeature<
            IRemoteEntityCreator<TEntity, TCreatePayload>,
            ExternalGatewayPayloadCreateAdapter<TIdentifier, TEntity, TCreatePayload, TResponse>,
            TCreatePayload
        >(
            definition =>
            {
                definition.Decorate<
                    RemoteTransactionThrowingEntityCreatorDecorator<TEntity, TCreatePayload>,
                    IRemoteEntityCreator<TEntity, TCreatePayload>
                >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);

                definition.AddService<
                    HttpGatewayCreator<TTag, TIdentifier, TCreatePayload, TEntity, TResponse>,
                    IExternalGatewayCreator<TIdentifier, TCreatePayload, TResponse>
                >(declarationPlace, ServiceLifetime);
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
    {
        methodName ??= nameof(AddUpdateFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        AddPayloadEntityUpdateFeature<
            IRemoteEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>,
            ExternalGatewayPayloadUpdaterAdapter<TIdentifier, TUpdatePayload, TEntity, TResponse>,
            TUpdatePayload
        >(
            definition =>
            {
                definition.Decorate<
                    RemoteTransactionThrowingPayloadUpdaterDecorator<TIdentifier, TEntity, TUpdatePayload>,
                    IRemoteEntityPayloadUpdater<TIdentifier, TEntity, TUpdatePayload>
                >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);

                definition.AddService<
                    HttpGatewayUpdater<TTag, TIdentifier, TUpdatePayload, TEntity, TResponse>,
                    IExternalGatewayUpdater<TIdentifier, TUpdatePayload, TResponse>
                >(declarationPlace, ServiceLifetime);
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
    {
        methodName ??= nameof(AddEnsureExistsFeature);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        AddEnsureExistsFeature<
            IRemoteEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>,
            ExternalGatewayPayloadEnsureExistsAdapter<TIdentifier, TEntity, TCreatePayload, TResponse>,
            TCreatePayload
        >(
            definition =>
            {
                definition.Decorate<
                    RemoteTransactionThrowingEntityEnsureExistsCreatorDecorator<TIdentifier, TEntity, TCreatePayload>,
                    IRemoteEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
                >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);

                definition.AddService<
                    HttpGatewayCreator<TTag, TIdentifier, TCreatePayload, TEntity, TResponse>,
                    IExternalGatewayEnsureExistsCreator<TIdentifier, TCreatePayload, TResponse>
                >(declarationPlace, ServiceLifetime);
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
    where TImplementation : class, IRemoteReader<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetRemoteReader);
        var key = DddConstants.Reader;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var definition = FeatureAggregate.GetOrCreate(key, declarationPlace);

        lifetime ??= ServiceLifetime;

        definition.AddService<
            TImplementation,
            IRemoteEntityReader<TIdentifier, TEntity>,
            IRemoteAllEntityReader<TIdentifier, TEntity>,
            IRemoteReader<TIdentifier, TEntity>
        >(declarationPlace, lifetime.Value);

        var sotDefinition = SourceOfTruth.ReadAggregate.GetOrCreate(key, declarationPlace);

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

        extension?.Invoke(definition);

        return this;
    }

    public ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse> SetRemover<TImplementation>(
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IRemoteEntityRemover<TIdentifier, TEntity>
    {
        methodName ??= nameof(SetRemover);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        OverwriteEntityRemover<
            IRemoteEntityRemover<TIdentifier, TEntity>,
            TImplementation
        >(
            definition =>
            {
                definition.Decorate<
                    RemoteTransactionThrowingEntityRemoverDecorator<TIdentifier, TEntity>,
                    IRemoteEntityRemover<TIdentifier, TEntity>
                >(declarationPlace, DddConstants.TransactionDecoratorsOrderByWeight);

                definition.AddService<
                    HttpGatewayRemover<TTag, TIdentifier, TEntity>,
                    IExternalGatewayRemover<TIdentifier>
                >(declarationPlace, ServiceLifetime);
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
