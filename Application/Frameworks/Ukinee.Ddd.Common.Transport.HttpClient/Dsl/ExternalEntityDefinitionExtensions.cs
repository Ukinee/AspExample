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
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl;

public class ApiTransportDddBuilderProxy<TTag, TIdentifier, TEntity>(ApiTransportEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
{
    public ApiTransportEntityModule<TTag, TIdentifier, TEntity> Module => module;

    public ApiTransportEntityModule<TTag, TIdentifier, TEntity> Register<TResponse>(
        Func<IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>, ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse>> factory,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TResponse : class
    {
        methodName ??= nameof(Register);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Transport.ApiFeature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        RegisterClear<TResponse>(
            dddBuilder =>
            {
                dddBuilder.SetRemoteReader<ExternalGatewayReaderAdapter<TIdentifier, TEntity, TResponse>>(
                    null,
                    definition =>
                    {
                        definition.AddService<
                            HttpGatewayReader<TTag, TIdentifier, TEntity, TResponse>,
                            IExternalGatewayReader<TIdentifier, TResponse>
                        >(declarationContext, ServiceLifetime.Scoped);
                    },
                    methodName,
                    filePath,
                    lineNumber
                );

                dddBuilder.SetRemover<ExternalGatewayRemoveAdapter<TIdentifier, TEntity>>(methodName, filePath, lineNumber);

                factory?.Invoke(dddBuilder);
            },
            ServiceLifetime.Scoped,
            methodName,
            filePath,
            lineNumber
        );

        return module;
    }

    public ApiTransportEntityModule<TTag, TIdentifier, TEntity> RegisterClear<TResponse>(
        Action<ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse>> action,
        ServiceLifetime serviceLifeTime = ServiceLifetime.Scoped,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TResponse : class
    {
        methodName ??= nameof(RegisterClear);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Transport.ApiFeature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = new DddDefinition<TIdentifier, TEntity>(declarationContext, module);
        module.FeatureNodes.Add(feature);

        var builder = new ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse>(
            module,
            feature,
            serviceLifeTime,
            DslConstants.Core.Transport.ApiFeature
        );

        action.Invoke(builder);

        return module;
    }
}

public static class ExternalEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(ApiTransportEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiTransportDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new ApiTransportDddBuilderProxy<TTag, TIdentifier, TEntity>(module);

        public ApiTransportEntityModule<TTag, TIdentifier, TEntity> WithServices(
            Action<IServiceCollection> action,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithServices);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Core.Transport.ApiFeature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var node = new ActionRegistererNode(declarationContext, action);

            module.Extensions.Add(node);

            return module;
        }
    }
}
