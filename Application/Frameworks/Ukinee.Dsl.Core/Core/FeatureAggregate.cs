namespace Ukinee.Ddd.DependencyInjection.Core;

public interface IFeature<out T>
where T : IFeature<T>
{
    public string Key { get; }

    public static abstract T Create(string key, DeclarationPlace declarationPlace);
}

public abstract class FeatureAggregate<TFeature>
where TFeature : IFeature<TFeature>
{
    private readonly List<TFeature> _features = [];

    public IEnumerable<TFeature> Features => _features;
    public IEnumerable<string> RegisteredKeys => Features.Select(s => s.Key);

    public TFeature GetOrCreate(string key, DeclarationPlace declarationPlace)
    {
        var existing = _features.FirstOrDefault(s => s.Key == key);

        if (existing is not null)
            return existing;

        var newDefinition = TFeature.Create(key, declarationPlace);

        OnCreate(newDefinition);

        _features.Add(newDefinition);

        return newDefinition;
    }

    protected virtual void OnCreate(TFeature feature) { }

    public TFeature? Get(string key) =>
        _features.FirstOrDefault(s => s.Key == key);
}

public class FeatureAggregateValidator(DeclarationPlace declarationPlace, FeatureAggregate<ServiceFeatureDefinition> feature) : IValidatorNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public void Validate(IDiagnosticSink sink, RegistrationPolicy policy)
    {
        foreach (var element in feature.Features)
        {
            element.Validate(sink, policy);
        }
    }
}
