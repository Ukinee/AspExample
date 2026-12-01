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

public class ModuleDefinition<TTag>(IServiceCollection serviceCollection, DeclarationPlace declarationPlace) : DslNode<DslNode>(declarationPlace)
{
    public ModuleDefinition<TTag> Entity<TIdentifier, TEntity>(
        Action<EntityDefinition<TTag, TIdentifier, TEntity>> builder,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        methodName ??= nameof(Entity);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var entityDefinition = new EntityDefinition<TTag, TIdentifier, TEntity>(declarationPlace);

        var registerer = new SingleSourceOfTruthRegisterer(declarationPlace);
        entityDefinition.Add(registerer);

        Add(entityDefinition);

        builder?.Invoke(entityDefinition);

        return this;
    }

    public void Build(RegistrationPolicy policy, IDiagnosticSink? sink = null)
    {
        sink ??= new ConsoleSink(new IndentationHelper());

        Validate(sink, policy);

        foreach (var node in Children)
        {
            node.Register(serviceCollection, policy);
        }
    }

    public override void Validate(IDiagnosticSink sink, RegistrationPolicy policy)
    {
        foreach (var node in Children)
        {
            node.Validate(sink, policy);
        }
    }
}
