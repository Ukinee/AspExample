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
    : DslNode<EntityDefinition<TTag>>(declarationPlace)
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
        AddChild(entityDefinition);

        builder?.Invoke(entityDefinition);

        return this;
    }

    public void Build(RegistrationPolicy policy)
    {
        ValidateAndThrow(policy);

        var descriptors = new List<ServiceDescriptor>();

        foreach (var entityDefinition in Children)
        {
            var visitor = new EntityDefinitionRegistererContext<TTag>(entityDefinition, policy);

            descriptors.AddRange(visitor.Descriptors);
        }

        foreach (var serviceDescriptor in descriptors)
        {
            serviceCollection.Add(serviceDescriptor);
        }
    }

    private void ValidateAndThrow(RegistrationPolicy policy)
    {
        var diagnostics = new List<IDiagnostic>();

        foreach (var entityDefinition in Children)
        {
            var visitor = new EntityDefinitionValidationContext<TTag>(entityDefinition, policy);

            entityDefinition.Accept(visitor);

            diagnostics.AddRange(visitor.Diagnostics);
        }

        if (diagnostics.Count > 0)
        {
            throw new NotImplementedException();
        }
    }
}
