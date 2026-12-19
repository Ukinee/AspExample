using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Diagnostics;

public class DuplicateOrderByDecoratorsDiagnostic : IDiagnostic
{
    private readonly ServiceFeatureDefinition _serviceFeatureDefinition;
    private readonly List<DecoratorDefinition> _duplicatingOrderByDecorators;

    public DuplicateOrderByDecoratorsDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> duplicatingOrderByDecorators)
    {
        _serviceFeatureDefinition = serviceFeatureDefinition;
        _duplicatingOrderByDecorators = duplicatingOrderByDecorators;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source => _serviceFeatureDefinition;
    public string Code => ServiceDiagnosticsCodes.DuplicateOrderByDecoratorsDiagnostic;

    public string Format()
    {
        var indentation = DescriberHelper.Indentation;

        var descriptions = DescriberHelper.DeclaredToString(
            _duplicatingOrderByDecorators,
            indentation,
            d => $"{d.ImplementationType} wraps {d.WrappingType} with weight: {d.OrderBy}"
        );

        var description = string.Join(Environment.NewLine, descriptions);

        return
            $"{nameof(ServiceFeatureDefinition)} with key '{_serviceFeatureDefinition.Key}' contains duplicate {nameof(DecoratorDefinition.OrderBy)} decorators:{Environment.NewLine}{description}";
    }
}
