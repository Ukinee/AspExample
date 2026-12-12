using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Dsl.Core;

public interface ISourceOfTruthRegistererNode : IRegistererNode;
public interface ITransportModuleNode : IEntityModuleNode;
public interface IStorageModuleNode : IEntityModuleNode;

public interface IModuleDefinitionNode : IExtensibleNode, ITraversableNode
{
    public List<IEntityDefinitionNode> Entities { get; }
}

public interface IEntityDefinitionNode : IExtensibleNode, ITraversableNode
{
    public IModuleDefinitionNode Parent { get; }

    public List<IEntityModuleNode> Modules { get; }
}

public interface IEntityModuleNode : IExtensibleNode, ITraversableNode
{
    public IEntityDefinitionNode Parent { get; }

    public List<IFeatureNode> FeatureNodes { get; }

    public ServiceFeatureAggregateNode ReadServiceFeatureAggregate { get; }
    public ServiceFeatureAggregateNode EditServiceFeatureAggregate { get; }
}

public interface IFeatureNode : IExtensibleNode, ITraversableNode
{
    public IEntityModuleNode Parent { get; }
}