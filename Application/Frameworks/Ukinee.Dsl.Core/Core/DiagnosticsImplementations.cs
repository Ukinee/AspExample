namespace Ukinee.Dsl.Core.Core;


public class ServiceFeatureAggregate
{
    private readonly List<ServiceFeatureDefinition> _features = [];
    public IReadOnlyCollection<ServiceFeatureDefinition> Features => _features;

    public ServiceFeatureDefinition GetOrCreate(string key, DeclarationContext declarationContext)
    {
        var existing = _features.FirstOrDefault(s => s.Key == key);

        if (existing is not null)
            return existing;

        var newDefinition = ServiceFeatureDefinition.Create(key, declarationContext);

        _features.Add(newDefinition);

        return newDefinition;
    }

    public ServiceFeatureDefinition? Get(string key) =>
        _features.FirstOrDefault(s => s.Key == key);
}


public class HangingDecoratorDiagnostic : IDiagnostic
{
    private readonly ServiceFeatureDefinition _serviceFeatureDefinition;

    public HangingDecoratorDiagnostic(ServiceFeatureDefinition serviceFeatureDefinition, List<DecoratorDefinition> hangingDecorators)
    {
        _serviceFeatureDefinition = serviceFeatureDefinition;
    }

    public DiagnosticSeverity Severity { get; }
    public INode Source => _serviceFeatureDefinition;
    public string Code { get; }

    public string Format(string indentation)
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
    public INode Source { get; }
    public string Code { get; }

    public string Format(string indentation)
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
    public INode Source { get; }
    public string Code { get; }

    public string Format(string indentation)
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
    public INode Source { get; }
    public string Code { get; }

    public string Format(string indentation)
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
    public INode Source => _serviceDslNode;
    public string Code { get; }

    public string Format(string indentation)
    {
        throw new NotImplementedException();
    }
}
