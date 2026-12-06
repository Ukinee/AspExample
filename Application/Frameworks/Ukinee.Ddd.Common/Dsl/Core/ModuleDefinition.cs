using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Implementations;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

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
        var declaration = new DeclarationPlace(methodName, filePath, lineNumber);

        return new ModuleDefinition<TTag>(serviceCollection, declaration);
    }
}

public class ModuleDefinition<TTag>(IServiceCollection serviceCollection, DeclarationPlace declarationPlace) : IModuleDefinitionNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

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
        var buildable = new EntityDefinition<TTag, TIdentifier, TEntity>(this, declarationPlace);

        var registerer = new SingleSourceOfTruthRegisterer(buildable, declarationPlace);
        buildable.Extensions.Add(registerer);

        Entities.Add(buildable);

        entityDefinition?.Invoke(buildable);

        return this;
    }

    public void Build(RegistrationPolicy policy, IDiagnosticSink? sink = null)
    {
        sink ??= new ConsoleSink(new IndentationHelper());

        Validate(sink, policy);

        foreach (var node in Traverse().OfType<IRegistererNode>())
            node.Register(serviceCollection, policy);
    }

    public void Validate(IDiagnosticSink sink, RegistrationPolicy policy)
    {
        foreach (var node in Traverse().OfType<IValidatorNode>())
            node.Validate(sink, policy);
    }

    public IEnumerable<INode> Traverse()
    {
        foreach (var entity in Entities)
        {
            yield return entity;

            foreach (var node in entity.Traverse())
                yield return node;
        }

        foreach (var extensionNode in Extensions)
            yield return extensionNode;
    }
}
