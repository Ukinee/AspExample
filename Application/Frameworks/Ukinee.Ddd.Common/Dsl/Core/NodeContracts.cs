namespace Ukinee.Ddd.Common.Dsl.Core;

public interface ITransportNode : IDddSourceOfTruth;
public interface IStorageNode : IDddSourceOfTruth;

public interface IDddSourceOfTruth
{
    public SourceOfTruthAggregate ReadAggregate { get; }
    public SourceOfTruthAggregate EditAggregate { get; }
}

public interface ISourceOfTruthRegistererNode;
public interface IOverridableNode;
