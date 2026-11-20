namespace Ukinee.Ddd.DependencyInjection.Core;

public sealed class RegistrationPolicy
{
    private readonly HashSet<Type> _ignored = new();
    private readonly HashSet<Type> _multiple = new();

    public RegistrationPolicy Ignore<T>()
    {
        _ignored.Add(typeof(T));

        return this;
    }

    public RegistrationPolicy AllowMultiple<T>()
    {
        _multiple.Add(typeof(T));

        return this;
    }

    public RegistrationPolicy Ignore(Type type)
    {
        _ignored.Add(type);

        return this;
    }

    public RegistrationPolicy AllowMultiple(Type type)
    {
        _multiple.Add(type);

        return this;
    }

    public bool IsIgnored(Type t) =>
        Matches(_ignored, t);

    public bool AllowsMultiple(Type t) =>
        Matches(_multiple, t);

    private static bool Matches(HashSet<Type> set, Type t)
    {
        if (set.Contains(t))
            return true;

        return t.IsGenericType && set.Contains(t.GetGenericTypeDefinition());
    }
}
