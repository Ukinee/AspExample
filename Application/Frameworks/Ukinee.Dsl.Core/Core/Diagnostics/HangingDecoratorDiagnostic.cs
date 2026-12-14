using Ukinee.Dsl.Core.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Core.Diagnostics;

public class HangingDecoratorDiagnostic : IDiagnostic
{
    private readonly ServiceFeatureDefinition _serviceFeatureDefinition;
    private readonly List<DecoratorDefinition> _hangingDecorators;

    public HangingDecoratorDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> hangingDecorators)
    {
        _serviceFeatureDefinition = serviceFeatureDefinition;
        _hangingDecorators = hangingDecorators;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source => _serviceFeatureDefinition;
    public string Code => ServiceDiagnosticsCodes.DuplicateServices;


    public string Format()
    {
        throw new NotImplementedException();
    }
}