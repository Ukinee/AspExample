using Ukinee.Dsl.Core.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Core.Diagnostics;

public class IgnoredInterfacesRegisteredDiagnostic : IDiagnostic
{
    private readonly ServiceFeatureDefinition _serviceFeatureDefinition;
    private readonly ServiceDefinition _ignoredDefinition;

    public IgnoredInterfacesRegisteredDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, ServiceDefinition ignoredDefinition)
    {
        _serviceFeatureDefinition = serviceFeatureDefinition;
        _ignoredDefinition = ignoredDefinition;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source => _serviceFeatureDefinition;
    public string Code => ServiceDiagnosticsCodes.DuplicateServices;

    public string Format()
    {
        throw new NotImplementedException();
    }
}