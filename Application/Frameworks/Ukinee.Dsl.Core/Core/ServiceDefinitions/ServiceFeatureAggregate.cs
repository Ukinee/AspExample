namespace Ukinee.Dsl.Core.Core.ServiceDefinitions;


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