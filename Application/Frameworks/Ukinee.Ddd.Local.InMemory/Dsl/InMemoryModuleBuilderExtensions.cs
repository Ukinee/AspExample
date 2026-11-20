using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Local.InMemory.Dsl;

public class InMemoryModuleDefinitionBuilder<TTag>(ModuleBuilder<TTag> builder)
{
    public ModuleBuilder<TTag> AddContext<TIdentifier, TEntity>(Action<InMemoryEntityDefinition<TTag, TIdentifier, TEntity>> contextConfigurator)
    {
        var definition = new InMemoryEntityDefinition<TTag, TIdentifier, TEntity> {
            Features = [],
        };

        contextConfigurator.Invoke(definition);
        builder.Definition.Contents.Add(definition);

        return builder;
    }
}

public static class InMemoryModuleBuilderExtensions
{
    extension<TTag>(ModuleBuilder<TTag> builder)
    {
        public InMemoryModuleDefinitionBuilder<TTag> InMemoryContext => new InMemoryModuleDefinitionBuilder<TTag>(builder);
    }
}
