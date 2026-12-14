using Ukinee.Dsl.Core.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Core.Diagnostics;

public class DuplicateOrderByDecoratorsDiagnostic : IDiagnostic
{
    private readonly List<DecoratorDefinition> _duplicatingOrderByDecorators;

    public DuplicateOrderByDecoratorsDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> duplicatingOrderByDecorators)
    {
        _duplicatingOrderByDecorators = duplicatingOrderByDecorators;
        Source = serviceFeatureDefinition;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source { get; }
    public string Code => ServiceDiagnosticsCodes.DuplicateOrderByDecoratorsDiagnostic;

    public string Format()
    {
        throw new NotImplementedException();
    }
}
