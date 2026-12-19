using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Diagnostics;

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
        var description = $"{DescriberHelper.Indentation}{_ignoredDefinition.DeclarationContext.ToString()}: {DescriberHelper.ServiceWithInterfaces(_ignoredDefinition)}";

        return
            $"{nameof(ServiceFeatureDefinition)} with key '{_serviceFeatureDefinition.Key}' contains service with ignored interfaces:{Environment.NewLine}{description}";
    }
}
