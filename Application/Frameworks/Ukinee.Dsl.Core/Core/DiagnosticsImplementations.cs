namespace Ukinee.Ddd.DependencyInjection.Core;

public class HangingDecoratorsDiagnostic : IDiagnostic
{
    private readonly FeatureDefinition _featureDefinition;

    public HangingDecoratorsDiagnostic(FeatureDefinition featureDefinition, List<DecoratorDefinition> hangingDecorators)
    {
        _featureDefinition = featureDefinition;
    }

    public DiagnosticSeverity Severity { get; }
    public IDslNode Node => _featureDefinition;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class DuplicateOrderByDecoratorsDiagnostic : IDiagnostic
{
    public DuplicateOrderByDecoratorsDiagnostic(FeatureDefinition featureDefinition, List<DecoratorDefinition> duplicatingOrderByDecorators)
    {
        throw new NotImplementedException();
    }

    public DiagnosticSeverity Severity { get; }
    public IDslNode Node { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class DuplicateDecoratorsDiagnostic : IDiagnostic
{
    public DuplicateDecoratorsDiagnostic(FeatureDefinition featureDefinition, List<DecoratorDefinition> duplicatingDecorators)
    {
        throw new NotImplementedException();
    }

    public DiagnosticSeverity Severity { get; }
    public IDslNode Node { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class IgnoredInterfacesRegisteredDiagnostic : IDiagnostic
{
    public IgnoredInterfacesRegisteredDiagnostic(FeatureDefinition featureDefinition, ServiceDefinition ignoredDefinition)
    {
        throw new NotImplementedException();
    }

    public DiagnosticSeverity Severity { get; }
    public IDslNode Node { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class DuplicateFeatureKeys : IDiagnostic
{
    public DuplicateFeatureKeys(FeatureAggregate featureAggregate, IEnumerable<FeatureDefinition> duplicatingFeatures)
    {
        throw new NotImplementedException();
    }

    public DiagnosticSeverity Severity { get; }
    public IDslNode Node { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}
