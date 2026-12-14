using Ukinee.Dsl.Core.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Core.Diagnostics;

public class DuplicateDecoratorsDiagnostic : IDiagnostic
{
    private readonly List<DecoratorDefinition> _duplicatingDecorators;

    public DuplicateDecoratorsDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> duplicatingDecorators)
    {
        _duplicatingDecorators = duplicatingDecorators;
        Source = serviceFeatureDefinition;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source { get; }
    public string Code => ServiceDiagnosticsCodes.DuplicateDecoratorsDiagnostic;

    public string Format()
    {
        throw new NotImplementedException();
    }
}