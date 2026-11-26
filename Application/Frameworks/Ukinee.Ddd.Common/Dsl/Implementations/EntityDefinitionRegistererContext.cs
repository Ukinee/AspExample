using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public class EntityDefinitionRegistererContext<TTag> : IDslContext
{
    public EntityDefinitionRegistererContext(EntityDefinition<TTag> node, RegistrationPolicy policy)
    {
        Node = node;
        Policy = policy;
    }

    public EntityDefinition<TTag> Node { get; }
    public RegistrationPolicy Policy { get; }

    public List<ServiceDescriptor> Descriptors { get; } = [];
}

public class EntityDefinitionValidationContext<TTag> : IDslContext
{
    public EntityDefinitionValidationContext(EntityDefinition<TTag> node, RegistrationPolicy policy)
    {
        Node = node;
        Policy = policy;
    }

    public EntityDefinition<TTag> Node { get; }
    public RegistrationPolicy Policy { get; }

    public List<IDiagnostic> Diagnostics { get; } = [];
}
