using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl.Diagnostics;

public static class RequireDatabaseVersioningSourceOfTruthValidatorHelper
{
    public static void TryAdd<TTag>(IModuleDefinitionNode moduleDefinitionNode, DeclarationContext declarationContext)
    {
        var validator = moduleDefinitionNode
            .Extensions
            .OfType<RequireDatabaseVersioningSourceOfTruthValidator<TTag>>()
            .FirstOrDefault();

        if (validator == null)
        {
            validator = new RequireDatabaseVersioningSourceOfTruthValidator<TTag>(moduleDefinitionNode, declarationContext);
            moduleDefinitionNode.Extensions.Add(validator);
        }

        validator.Register(declarationContext);
    }
}
