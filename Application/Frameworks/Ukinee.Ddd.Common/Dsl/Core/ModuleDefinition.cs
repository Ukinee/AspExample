using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Implementations;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Dsl.Core;

public static class ModuleDefinitionExtensions
{
    public static ModuleDefinition<TTag> RegisterModule<TTag>(
        this IServiceCollection serviceCollection,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(RegisterModule);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var declarationContext = new DeclarationContext(declarationPlace, null);

        return new ModuleDefinition<TTag>(serviceCollection, declarationContext);
    }
}

public class ModuleDefinition<TTag>(IServiceCollection serviceCollection, DeclarationContext declarationContext) : IModuleDefinitionNode
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;

    public List<IExtensionNode> Extensions { get; } = [];
    public List<IEntityDefinitionNode> Entities { get; } = [];

    public ModuleDefinition<TTag> Entity<TIdentifier, TEntity>(
        Action<EntityDefinition<TTag, TIdentifier, TEntity>> entityDefinition,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        methodName ??= nameof(Entity);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var declarationContext = new DeclarationContext(declarationPlace, null);
        var buildable = new EntityDefinition<TTag, TIdentifier, TEntity>(this, declarationContext);

        var registerer = new SingleSourceOfTruthRegisterer(buildable, declarationContext);
        buildable.Extensions.Add(registerer);

        Entities.Add(buildable);

        entityDefinition?.Invoke(buildable);

        return this;
    }

    public void Build(RegistrationPolicy policy, StructuredViewOptions viewOptions = StructuredViewOptions.Diagnostics, IStructuredSink? sink = null)
    {
        sink ??= new ConsoleSink();

        Validate(sink, policy, viewOptions);

        foreach (var node in Traverse().OfType<IRegistererNode>())
            node.Register(serviceCollection, policy);
    }

    private void Validate(IStructuredSink sink, RegistrationPolicy policy, StructuredViewOptions viewOptions)
    {
        var context = new TraversalContext(sink, viewOptions, policy, "  ");

        var structuredString = ToStructuredString(context);

        sink.Show("", new FuncStructuredView(_ => structuredString));

        sink.Flush();
    }

    public string ToStructuredString(TraversalContext context)
    {
        using (context.ContextScope(DeclarationContext))
        {
            var builder = new StringBuilder();

            context.AddHeader(this, builder);

            using (context.IndentationScope())
            {
                context.AddEnumeration("Entities", Entities, builder, false);
                context.AddEnumeration("Extensions", Extensions, builder, false);
            }

            return builder.ToString();
        }
    }

    public IEnumerable<INode> Traverse()
    {
        foreach (var entity in Entities)
        foreach (var node in entity.Traverse())
            yield return node;

        foreach (var extensionNode in Extensions)
            yield return extensionNode;
    }
}
