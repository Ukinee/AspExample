using System.Diagnostics;
using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.HttpClient.Dsl.RequireApiConfiguration;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl;

public static class ExternalModuleBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity>(EntityDefinition<TTag, TIdentifier, TEntity> entityDefinition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public EntityDefinition<TTag, TIdentifier, TEntity> ApiTransportContext(
            Action<ApiTransportEntityModule<TTag, TIdentifier, TEntity>> builder,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string? methodName = null
        )
        {
            Debug.Assert(nameof(ApiTransportContext) == DslConstants.Core.Transport.ApiTransportContext);
            methodName ??= nameof(ApiTransportContext);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Core.Transport.ApiFeature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var root = entityDefinition.Parent;
            RequireApiDatasourceValidatorNode<TTag>.TryAdd(root, declarationContext);

            var apiTransportEntityModule = new ApiTransportEntityModule<TTag, TIdentifier, TEntity>(entityDefinition, declarationContext);
            entityDefinition.Modules.Add(apiTransportEntityModule);

            builder.Invoke(apiTransportEntityModule);

            return entityDefinition;
        }
    }
}
