using System;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl;

public class RemoteModuleExtensionsBuilder<TTag>(ModuleDefinition<TTag> module)
{
    public ModuleDefinition<TTag> Register(
        Action<IHttpClientBuilder> httpClientBuilder,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Transport.ApiFeature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var definition = new ApiDatasourceDefinition(
            serviceCollection =>
            {
                var builder = serviceCollection.AddHttpClient(typeof(TTag).Name);

                httpClientBuilder.Invoke(builder);
            },
            declarationContext
        );

        module.Extensions.Add(definition);

        return module;
    }
}

public static class RemoteDatasourceModuleBuilderExtensions
{
    extension<TTag>(ModuleDefinition<TTag> module)
    {
        public RemoteModuleExtensionsBuilder<TTag> ApiDatasource => new RemoteModuleExtensionsBuilder<TTag>(module);
    }
}
