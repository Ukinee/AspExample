using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Synchronization.Dsl;

public static class SyncServerConsistencyValidatorHelper
{
    public static void AddIfNotExists<TTag, TIdentifier, TEntity>(IEntityModuleNode moduleNode, DeclarationContext declarationContext)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        if (moduleNode.Extensions.OfType<SyncServerConsistencyValidator<TTag, TIdentifier, TEntity>>().Any())
            return;

        var validator = new SyncServerConsistencyValidator<TTag, TIdentifier, TEntity>(moduleNode, declarationContext);

        moduleNode.Extensions.Add(validator);
    }
}