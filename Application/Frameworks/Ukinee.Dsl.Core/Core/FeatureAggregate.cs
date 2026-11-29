namespace Ukinee.Ddd.DependencyInjection.Core;

public abstract class FeatureAggregate<TFeature>(DeclarationPlace declarationPlace) : DslNode<TFeature>(declarationPlace)
where TFeature : DslNode, IDslFeatureNode<TFeature>
{
    public TFeature GetOrCreate(string key, DeclarationPlace declarationPlace)
    {
        var existing = Children.FirstOrDefault(s => s.Key == key);

        if (existing is not null)
            return existing;

        var newDefinition = TFeature.Create(key, declarationPlace);

        Add(newDefinition);

        return newDefinition;
    }

    public TFeature? Get(string key) =>
        Children.FirstOrDefault(s => s.Key == key);

    public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        var duplicatingFeatures = Children
            .GroupBy(f => f.Key)
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .ToList();

        if (duplicatingFeatures.Count > 0)
            sink.Report(new DuplicateFeatureKeys<TFeature>(this, duplicatingFeatures));

        foreach (var node in Nodes)
            node.Validate(sink, registrationPolicy);
    }
}

public interface IDslFeatureNode<T> : IDslNode
where T : IDslFeatureNode<T>
{
    public string Key { get; }

    public static abstract T Create(string key, DeclarationPlace declarationPlace);
}
