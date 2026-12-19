using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl.RequireApiConfiguration;

public class RequireApiDatasourceValidatorNode<TTag>(
    IModuleDefinitionNode moduleDefinition,
    DeclarationContext declarationContext
) : IExtensionNode
{
    private List<DeclarationContext> _requiringApiDeclarationContexts = [];

    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension;

    public static void TryAdd(IModuleDefinitionNode moduleDefinition, DeclarationContext declarationContext)
    {
        var validator = moduleDefinition.Extensions.OfType<RequireApiDatasourceValidatorNode<TTag>>().FirstOrDefault();

        if (validator == null)
        {
            validator = new RequireApiDatasourceValidatorNode<TTag>(moduleDefinition, declarationContext);
            moduleDefinition.Extensions.Add(validator);
        }

        validator._requiringApiDeclarationContexts.Add(declarationContext);
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
        var hasDefinition = moduleDefinition.Extensions.OfType<ApiDatasourceDefinition>().Any();

        if (!hasDefinition)
        {
            visitor.Report(new MissingApiConfigurationDiagnostic(moduleDefinition, _requiringApiDeclarationContexts));
        }
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);
    }
}
