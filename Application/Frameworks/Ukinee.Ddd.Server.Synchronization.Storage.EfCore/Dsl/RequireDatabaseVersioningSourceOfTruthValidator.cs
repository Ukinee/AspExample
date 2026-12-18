using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl.Diagnostics;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Visitors;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl;

public class RequireDatabaseVersioningSourceOfTruthValidator<TTag>(
    IModuleDefinitionNode moduleDefinitionNode,
    DeclarationContext declarationContext
) : IExtensionNode
{
    private readonly List<DeclarationContext> _contextsRequiringVersioning = [];

    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension;
    
    public IReadOnlyCollection<DeclarationContext> ContextsRequiringVersioning => _contextsRequiringVersioning;

    public void Register(DeclarationContext context)
    {
        _contextsRequiringVersioning.Add(context);
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
        var interfaces = moduleDefinitionNode
            .Traverse()
            .OfType<IRegistererNode>()
            .SelectMany(r => r.RegisteringTypes)
            .ToList();

        var hasInterceptor = interfaces.Any(i => i == typeof(SaveChangesVersionInterceptor<TTag>));
        var hasStrategy = interfaces.Any(i => i == typeof(IDatabaseVersionStrategy<TTag>));

        if (!hasInterceptor || !hasStrategy)
        {
            visitor.Report(new MissingDatabaseVersioningDiagnostics(moduleDefinitionNode, ContextsRequiringVersioning));
        }
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);
    }
}
