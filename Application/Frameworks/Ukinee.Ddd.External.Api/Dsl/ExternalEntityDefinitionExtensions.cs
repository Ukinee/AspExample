using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.GatewayServices;
using Ukinee.Ddd.External.Api.UseCaseServicesAdapters;
using Ukinee.Ddd.External.Contracts;

namespace Ukinee.Ddd.External.Api.Dsl;

public class ApiTransportDddBuilderProxy<TTag, TIdentifier, TEntity>(ApiTransportEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
{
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
                        >(declarationPlace, ServiceLifetime.Scoped);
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

        var feature = new DddDefinition<TIdentifier, TEntity>(declarationPlace);
        var builder = new ApiTransportDddBuilder<TTag, TIdentifier, TEntity, TResponse>(module, feature, serviceLifeTime);

        action.Invoke(builder);

        module.Add(feature);

        return module;
    }
}

public static class ExternalEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(ApiTransportEntityModule<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiTransportDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new ApiTransportDddBuilderProxy<TTag, TIdentifier, TEntity>(definition);

        public ApiTransportEntityModule<TTag, TIdentifier, TEntity> WithServices(Action<IServiceCollection> action)
        {
            definition.UserServices.Add(action);

            return definition;
        }
    }
}
