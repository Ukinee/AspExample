// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public partial record ModuleDefinition<TTag>
    {
        public record RemoteEntityDefinition<TIdentifier, TEntity> : EntityDefinition<TIdentifier, TEntity>;
    }
}
