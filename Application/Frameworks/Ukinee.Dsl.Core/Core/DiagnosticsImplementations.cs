namespace Ukinee.Ddd.DependencyInjection.Core;

public class HangingDecoratorDiagnostic : IDiagnostic
{
    private readonly ServiceFeatureDefinition _serviceFeatureDefinition;

    public HangingDecoratorDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> hangingDecorators)
    {
        _serviceFeatureDefinition = serviceFeatureDefinition;
    }

    public DiagnosticSeverity Severity { get; }
    public object Source => _serviceFeatureDefinition;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class DuplicateOrderByDecoratorsDiagnostic : IDiagnostic
{
    public DuplicateOrderByDecoratorsDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> duplicatingOrderByDecorators)
    {
        throw new NotImplementedException();
    }

    public DiagnosticSeverity Severity { get; }
    public object Source { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class DuplicateDecoratorsDiagnostic : IDiagnostic
{
    public DuplicateDecoratorsDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> duplicatingDecorators)
    {
        throw new NotImplementedException();
    }

    public DiagnosticSeverity Severity { get; }
    public object Source { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class IgnoredInterfacesRegisteredDiagnostic : IDiagnostic
{
    public IgnoredInterfacesRegisteredDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, ServiceDefinition ignoredDefinition)
    {
        throw new NotImplementedException();
    }

    public DiagnosticSeverity Severity { get; }
    public object Source { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class DuplicateFeatureKeys<TFeature>(FeatureAggregate<TFeature> featureAggregate, IEnumerable<TFeature> duplicatingFeatures)
    : IDiagnostic
where TFeature : IFeature<TFeature>
{
    public object Source { get; } = featureAggregate;
    public DiagnosticSeverity Severity { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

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
    public object Source => _serviceDslNode;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}
