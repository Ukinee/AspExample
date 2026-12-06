using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Utils;

namespace Ukinee.Ddd.Common.Dsl.Core;

public interface ISourceOfTruthRegistererNode : IRegistererNode;

public interface IModuleDefinitionNode : IExtensibleNode, INode
{
    public List<IEntityDefinitionNode> Entities { get; }

    public IEnumerable<INode> Traverse();
}

public interface IEntityDefinitionNode : IExtensibleNode, INode
{
    public IModuleDefinitionNode Parent { get; }

    public List<IEntityModuleNode> Modules { get; }
    public List<IValidatorNode> CrossModuleValidators { get; }

    public IEnumerable<INode> Traverse();
}

public interface ITransportModuleNode : IEntityModuleNode;
public interface IStorageModuleNode : IEntityModuleNode;

public interface IEntityModuleNode : IExtensibleNode, INode
{
    public IEntityDefinitionNode Parent { get; }

    public List<IFeatureNode> Features { get; }
    public List<IValidatorNode> CrossFeatureValidators { get; }

    public SourceOfTruthAggregate ReadAggregate { get; }
    public SourceOfTruthAggregate EditAggregate { get; }

    public IEnumerable<INode> Traverse();
}

public interface IFeatureNode : IExtensibleNode, INode
{
    public IEntityModuleNode Parent { get; }
    public List<IValidatorNode> Validators { get; }

    public IEnumerable<INode> Traverse();
}

public class ServiceFeatureAggregateNode : FeatureAggregate<ServiceFeatureDefinition>, IFeatureNode, IRegistererNode
{
    public ServiceFeatureAggregateNode(DeclarationPlace declarationPlace, IEntityModuleNode parent)
    {
        DeclarationPlace = declarationPlace;
        Parent = parent;
        Validators.Add(new FeatureAggregateValidator(declarationPlace, this));
    }

    public IEntityModuleNode Parent { get; }
    public DeclarationPlace DeclarationPlace { get; }

    public List<IExtensionNode> Extensions { get; } = [];
    public List<IValidatorNode> Validators { get; } = [];

    public IEnumerable<INode> Traverse()
    {
        foreach (var extensionNode in Extensions)
            yield return extensionNode;

        foreach (var validatorNode in Validators)
            yield return validatorNode;
    }

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        OnRegister(serviceCollection, policy);

        foreach (var feature in Features)
        {
            var services = feature.Compile();

            PayloadHelper.AddFiltered(serviceCollection, policy, services.Select(x => x.ServiceDescriptor));
        }
    }

    protected virtual void OnRegister(IServiceCollection serviceCollection, RegistrationPolicy policy) { }
}
