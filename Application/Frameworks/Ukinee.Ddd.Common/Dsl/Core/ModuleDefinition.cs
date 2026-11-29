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
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declaration = new DeclarationPlace(filePath, lineNumber);

        return new ModuleDefinition<TTag>(serviceCollection, declaration);
    }
}

public class ModuleDefinition<TTag>(IServiceCollection serviceCollection, DeclarationPlace declarationPlace) 
    : DslNode<DslNode>(declarationPlace)
{
    public ModuleDefinition<TTag> Entity<TIdentifier, TEntity>(
        Action<EntityDefinition<TTag, TIdentifier, TEntity>> builder,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        var declaration = new DeclarationPlace(filePath, lineNumber);
        var entityDefinition = new EntityDefinition<TTag, TIdentifier, TEntity>(declaration);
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
