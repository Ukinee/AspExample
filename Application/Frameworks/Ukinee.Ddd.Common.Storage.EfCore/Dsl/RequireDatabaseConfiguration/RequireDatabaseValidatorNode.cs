using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl.RequireDatabaseConfiguration;

public class RequireDatabaseValidatorNode<TTag>(IModuleDefinitionNode moduleDefinition, DeclarationContext declarationContext) : IExtensionNode
{
    private List<DeclarationContext> _contextsRequiringDatabase = [];

    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension;

    public void Accept(DslDiagnosticVisitor visitor)
    {
        var hasContext = moduleDefinition
            .Traverse()
            .OfType<IRegistererNode>()
            .SelectMany(r => r.RegisteringTypes)
            .Any(t => t == typeof(TaggedDbContext<TTag>));

        if (!hasContext)
        {
            visitor.Report(new MissingDatabaseConfigurationDiagnostic(moduleDefinition, _contextsRequiringDatabase));
        }
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);
    }

    public static void TryAdd(IModuleDefinitionNode moduleDefinition, DeclarationContext declarationContext)
    {
        var validator = moduleDefinition.Extensions.OfType<RequireDatabaseValidatorNode<TTag>>().FirstOrDefault();

        if (validator == null)
        {
            validator = new RequireDatabaseValidatorNode<TTag>(moduleDefinition, declarationContext);
            moduleDefinition.Extensions.Add(validator);
        }

        validator._contextsRequiringDatabase.Add(declarationContext);
    }
}
