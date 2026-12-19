using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Diagnostics;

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
        var indentation = DescriberHelper.Indentation;

        var description = DescriberHelper.DeclaredToString(
            _hangingDecorators,
            indentation,
            n => $"{n.ImplementationType} wraps {n.WrappingType}"
        );

        return $"{nameof(ServiceFeatureDefinition)} with key '{_serviceFeatureDefinition.Key}' contains hanging decorators:{Environment.NewLine}{description}";
    }
}
