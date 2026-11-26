using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.External.Api.Dsl;

public class ExternalModuleDefinitionBuilder<TTag>(ModuleBuilder<TTag> builder)
{
    public ModuleBuilder<TTag> AddRemoteContext<TIdentifier, TEntity>(Action<RemoteEntityDefinition<TTag, TIdentifier, TEntity>> factory)
    {
        var definition = new RemoteEntityDefinition<TTag, TIdentifier, TEntity> {
            Features = [],
        };

        factory.Invoke(definition);
        builder.Definition.EntityDefinitions.Add(definition);

        return builder;
    }
}

public static class ExternalModuleBuilderExtensions
{
    extension<TTag>(ModuleBuilder<TTag> builder)
    {
        public ExternalModuleDefinitionBuilder<TTag> ApiContexts => new ExternalModuleDefinitionBuilder<TTag>(builder);
    }
}