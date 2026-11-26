// ReSharper disable once CheckNamespace
using Ukinee.Ddd.Common.Dsl.Core;

namespace Ukinee.Ddd.DependencyInjection.Core
{
    public record RemoteEntityDefinition<TTag, TIdentifier, TEntity> : EntityDefinition<TTag, TIdentifier, TEntity>;
}
