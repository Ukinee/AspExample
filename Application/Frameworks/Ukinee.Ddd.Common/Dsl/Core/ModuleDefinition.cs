using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Implementations;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;
using Ukinee.Dsl.Core.Visitors;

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
        var featureInformation = new FeatureInformation(DslConstants.Core.Dsl.ModuleFeature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        return new ModuleDefinition<TTag>(serviceCollection, declarationContext);
    }
}

public class ModuleDefinition<TTag>(IServiceCollection serviceCollection, DeclarationContext declarationContext) : IModuleDefinitionNode
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Module;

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
        var featureInformation = new FeatureInformation(DslConstants.Core.Dsl.EntityFeature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var buildable = new EntityDefinition<TTag, TIdentifier, TEntity>(this, declarationContext);

        var registerer = new SingleSourceOfTruthRegisterer(buildable, declarationContext);
        buildable.Extensions.Add(registerer);

        Entities.Add(buildable);

        entityDefinition?.Invoke(buildable);

        return this;
    }

    public void Build(RegistrationPolicy policy, VisitorNodeTypes visitorNodeTypes = VisitorNodeTypes.All, IDiagnosticSink? sink = null)
    {
        sink ??= new ConsoleSink();

        Validate(sink, policy, visitorNodeTypes);

        foreach (var node in Traverse().OfType<IRegistererNode>())
            node.Register(serviceCollection, policy);
    }

    private void Validate(IDiagnosticSink sink, RegistrationPolicy policy, VisitorNodeTypes visitorNodeTypes)
    {
        var visitor = new DslDiagnosticVisitor(sink, policy, visitorNodeTypes);

        visitor.Visit(this);

        sink.Flush();
    }

    public ModuleDefinition<TTag> ShowDebugString(
        string singleIndentation = "    ",
        VisitorViewOptions visitorViewOptions = VisitorViewOptions.NodeFeatureDescriptions,
        VisitorNodeTypes visitableVisitorNodeTypes = VisitorNodeTypes.Module | VisitorNodeTypes.EntityDefinition | VisitorNodeTypes.EntityModule
    )
    {
        var visitor = new DslDebugViewVisitor(singleIndentation, visitorViewOptions, visitableVisitorNodeTypes);

        visitor.Visit(this);

        Console.WriteLine(visitor.Builder.ToString());

        return this;
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
        visitor.Visit(Entities);
        visitor.Visit(Extensions);
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        using (visitor.IndentationScope())
        {
            visitor.AddEnumeration("Entities", Entities, false);
            visitor.AddEnumeration("Extensions", Extensions, false);
        }
    }

    public IEnumerable<INode> Traverse()
    {
        yield return this;

        foreach (var entity in Entities)
        foreach (var node in entity.Traverse())
            yield return node;

        foreach (var extensionNode in Extensions)
            yield return extensionNode;
    }
}
