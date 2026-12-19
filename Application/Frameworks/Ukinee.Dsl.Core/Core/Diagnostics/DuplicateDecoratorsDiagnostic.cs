using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Diagnostics;

public class DuplicateDecoratorsDiagnostic : IDiagnostic
{
    private readonly ServiceFeatureDefinition _serviceFeatureDefinition;
    private readonly List<DecoratorDefinition> _duplicatingDecorators;

    public DuplicateDecoratorsDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> duplicatingDecorators)
    {
        _serviceFeatureDefinition = serviceFeatureDefinition;
        _duplicatingDecorators = duplicatingDecorators;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => _serviceFeatureDefinition;
    public string Code => ServiceDiagnosticsCodes.DuplicateDecoratorsDiagnostic;

    public string Format()
    {
        var indentation = DescriberHelper.Indentation;

        var description = DescriberHelper.DeclaredToString(
            _duplicatingDecorators,
            indentation,
            n => $"{n.ImplementationType} wraps {n.WrappingType}"
        );

        return $"{nameof(ServiceFeatureDefinition)} with key '{_serviceFeatureDefinition.Key}' contains duplicate decorators:{Environment.NewLine}{description}";
    }
}
