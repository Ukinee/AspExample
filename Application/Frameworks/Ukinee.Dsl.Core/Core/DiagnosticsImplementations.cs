namespace Ukinee.Ddd.DependencyInjection.Core;

public class HangingDecoratorDiagnostic : IDiagnostic
{
    private readonly ServiceDslNode _serviceFeatureDefinition;

    public HangingDecoratorDiagnostic(ServiceDslNode serviceFeatureDefinition, List<DecoratorDefinition> hangingDecorators)
    {
        _serviceFeatureDefinition = serviceFeatureDefinition;
    }

    public DiagnosticSeverity Severity { get; }
    public IDslNode Node => _serviceFeatureDefinition;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}

public class DuplicateOrderByDecoratorsDiagnostic : IDiagnostic
{
    public DuplicateOrderByDecoratorsDiagnostic(ServiceDslNode serviceFeatureDefinition, List<DecoratorDefinition> duplicatingOrderByDecorators)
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
    public DuplicateDecoratorsDiagnostic(ServiceDslNode serviceFeatureDefinition, List<DecoratorDefinition> duplicatingDecorators)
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
    public IgnoredInterfacesRegisteredDiagnostic(ServiceDslNode serviceFeatureDefinition, ServiceDefinition ignoredDefinition)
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

public class DuplicateFeatureKeys<TFeature> : IDiagnostic
where TFeature : DslNode, IDslFeatureNode<TFeature>
{
    public DuplicateFeatureKeys(FeatureAggregate<TFeature> featureAggregate, IEnumerable<TFeature> duplicatingFeatures)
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

public class DuplicateServices : IDiagnostic
{
    private readonly ServiceDslNode _serviceDslNode;
    private readonly IReadOnlyList<IGrouping<IInterfaceDefinition, ServiceDefinition>> _duplicatingServices;

    public DuplicateServices(ServiceDslNode serviceDslNode, IReadOnlyList<IGrouping<IInterfaceDefinition, ServiceDefinition>> duplicatingServices)
    {
        _serviceDslNode = serviceDslNode;
        _duplicatingServices = duplicatingServices;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public IDslNode Node => _serviceDslNode;

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}
