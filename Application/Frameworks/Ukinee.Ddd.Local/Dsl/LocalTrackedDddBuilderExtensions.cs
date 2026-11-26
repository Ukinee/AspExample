using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.Authorization;

namespace Ukinee.Ddd.Local.Dsl;

public static class LocalTrackedDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TDefinition>(ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition> builder)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
    {
        public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AllowAllAccess() =>
            builder.SetAccessExpressionProvider<AllowAllEntityAccessExpressionProvider<TIdentifier, TEntity>>();

        public TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> DenyAllAccess() =>
            builder.SetAccessExpressionProvider<DenyAllEntityAccessExpressionProvider<TIdentifier, TEntity>>();
    }
}
