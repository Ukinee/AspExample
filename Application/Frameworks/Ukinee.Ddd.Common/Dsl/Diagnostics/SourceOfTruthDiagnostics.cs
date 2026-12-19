using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Dsl.Implementations;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Dsl.Diagnostics;

public class MultipleSourcesOfTruthAreNotSupported<T>(T source, IEntityDefinitionNode definitionNode) : IDiagnostic
where T : IExtensionNode
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => source;
    public string Code => DslConstants.Core.Dsl.Diagnostics.MultipleSourcesOfTruthAreNotSupported;

    public string Format()
    {
        var nodeName = DescriberHelper.TypeName(definitionNode.GetType());

        return
            $"{nodeName} must contain a single element in {nameof(definitionNode.Modules)} by default. If you are using a bridge between them (such as a Synchronization module), "
            + $"make sure it overwrites {nameof(SingleSourceOfTruthRegisterer)} in {nodeName}.{nameof(IEntityDefinitionNode.Extensions)}";
    }
}

public class NoSourceOfTruthRegistered<T>(IEntityDefinitionNode definitionNode, T source) : IDiagnostic
where T : IExtensionNode
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source => source;
    public string Code => DslConstants.Core.Dsl.Diagnostics.NoSourceOfTruthRegistered;

    public string Format()
    {
        var nodeName = DescriberHelper.TypeName(definitionNode.GetType());

        return $"{nodeName} must contain a single element in {nameof(definitionNode.Modules)}. "
               + $"Use a module implementing either {nameof(ITransportModuleNode)} (transport) or {nameof(IStorageModuleNode)} (storage).";
    }
}
