using Ukinee.Dsl.Core.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Core.Diagnostics;

public class DuplicateServices : IDiagnostic
{
    private readonly ServiceFeatureDefinition _serviceDslNode;
    private readonly IReadOnlyList<IGrouping<IInterfaceDefinition, ServiceDefinition>> _duplicatingServices;

    public DuplicateServices(ServiceFeatureDefinition serviceDslNode, IReadOnlyList<IGrouping<IInterfaceDefinition, ServiceDefinition>> duplicatingServices)
    {
        _serviceDslNode = serviceDslNode;
        _duplicatingServices = duplicatingServices;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => _serviceDslNode;
    public string Code => ServiceDiagnosticsCodes.DuplicateServices;

    public string Format()
    {
        throw new NotImplementedException();
    }
}