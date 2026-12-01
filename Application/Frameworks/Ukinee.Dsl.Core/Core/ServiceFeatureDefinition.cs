using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Utils;

namespace Ukinee.Ddd.DependencyInjection.Core;

public class ServiceDslNode(DeclarationPlace declarationPlace) : EmptyDslNode(declarationPlace)
{
    public List<ServiceDefinition> Services { get; } = [];
    public List<DecoratorDefinition> Decorators { get; } = [];

    public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        var servicesTypes = Services
            .SelectMany(s => s.Interfaces.Select(i => i.InterfaceType).Prepend(s.ImplementationType))
            .ToList();

        var hangingDecorators = Decorators
            .Where(decorator => !servicesTypes.Contains(decorator.WrappingType))
            .ToList();

        if (hangingDecorators.Count > 0)
            sink.Report(new HangingDecoratorDiagnostic(this, hangingDecorators));

        var duplicatingOrderByDecorators = Decorators
            .GroupBy(d => (d.WrappingType, d.OrderBy))
            .Where(g => g.Count() > 1)
            .SelectMany(pairing => pairing)
            .ToList();

        if (duplicatingOrderByDecorators.Count > 0)
            sink.Report(new DuplicateOrderByDecoratorsDiagnostic(this, duplicatingOrderByDecorators));

        var duplicatingDecorators = Decorators
            .GroupBy(d => (d.ImplementationType, d.WrappingType))
            .Where(g => g.Count() > 1)
            .SelectMany(pairing => pairing)
            .ToList();

        if (duplicatingDecorators.Count > 0)
            sink.Report(new DuplicateDecoratorsDiagnostic(this, duplicatingDecorators));

        var registeredIgnoredTypes = Services
            .Where(service => service
                .Interfaces
                .Select(i => i.InterfaceType)
                .Any(registrationPolicy.IsIgnored)
            )
            .ToList();

        foreach (var ignoredDefinition in registeredIgnoredTypes)
            sink.Report(new IgnoredInterfacesRegisteredDiagnostic(this, ignoredDefinition));

        var interfaceEqualityComparer = EqualityComparer<IInterfaceDefinition>
            .Create(
                (lhs, rhs) => lhs?.InterfaceType == rhs?.InterfaceType,
                def => def.InterfaceType.GetHashCode()
            );

        var duplicatingServices = Services
            .SelectMany(
                s => s.Interfaces,
                (item, key) => (Key: key, Element: item)
            )
            .ToLookup(x => x.Key, x => x.Element, interfaceEqualityComparer)
            .Where(e => e.Count() > 1)
            .ToList();

        if (duplicatingServices.Count > 0)
            sink.Report(new DuplicateServices(this, duplicatingServices));
    }

    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        var services = Compile();

        PayloadHelper.AddFiltered(serviceCollection, policy, services.Select(x => x.ServiceDescriptor));
    }

    public IEnumerable<DeclaredService> Compile()
    {
        foreach (var service in Services)
        {
            var descriptor = service.ServiceSource.Describe();

            yield return ApplyDecorators(
                new DeclaredService(
                    service.DeclarationPlace,
                    descriptor
                )
            );

            foreach (var interfaceDefinition in service.Interfaces)
            {
                yield return ApplyDecorators(
                    new DeclaredService(
                        service.DeclarationPlace,
                        interfaceDefinition.ToServiceDescriptor(service.ServiceLifetime)
                    )
                );
            }
        }
    }

    private DeclaredService ApplyDecorators(DeclaredService declared)
    {
        var serviceType = declared.ServiceDescriptor.ServiceType;

        var matching = Decorators
            .Where(d => d.WrappingType == serviceType)
            .OrderBy(d => d.OrderBy)
            .ToList();

        if (matching.Count == 0)
            return declared;

        var descriptor = declared.ServiceDescriptor;

        foreach (var decorator in matching)
            descriptor = Wrap(descriptor, decorator.ImplementationType);

        return declared with { ServiceDescriptor = descriptor };
    }

    private static ServiceDescriptor Wrap(ServiceDescriptor inner, Type decoratorType)
    {
        if (inner.ImplementationType is null && inner.ImplementationFactory is null)
            throw new InvalidOperationException($"Cannot decorate instance-based descriptor for {inner.ServiceType}.");

        var innerFactory = inner.ImplementationFactory
                           ?? (sp => ActivatorUtilities.CreateInstance(sp, inner.ImplementationType!));

        return ServiceDescriptor.Describe(
            inner.ServiceType,
            sp => ActivatorUtilities.CreateInstance(sp, decoratorType, innerFactory(sp)),
            inner.Lifetime
        );
    }
}

public class ServiceFeatureDefinition : ServiceDslNode, IDslFeatureNode<ServiceFeatureDefinition>
{
    private ServiceFeatureDefinition(string key, DeclarationPlace declarationPlace) : base(declarationPlace)
    {
        Key = key;
    }

    public string Key { get; }

    public static ServiceFeatureDefinition Create(string key, DeclarationPlace declarationPlace)
    {
        return new ServiceFeatureDefinition(key, declarationPlace);
    }
}

public interface IInterfaceDefinition
{
    public Type ImplementationType { get; }
    public Type InterfaceType { get; }

    public ServiceDescriptor ToServiceDescriptor(ServiceLifetime serviceLifetime);
}

public record InterfaceDefinition<TImplementation, TInterface> : IInterfaceDefinition
where TImplementation : class, TInterface
where TInterface : class
{
    public InterfaceDefinition(DeclarationPlace declarationPlace)
    {
        ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationPlace, ImplementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationPlace, ImplementationType);
    }

    public Type ImplementationType => typeof(TImplementation);
    public Type InterfaceType => typeof(TInterface);

    public ServiceDescriptor ToServiceDescriptor(ServiceLifetime serviceLifetime)
    {
        return serviceLifetime switch {
            ServiceLifetime.Singleton => ServiceDescriptor.Singleton<TInterface, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceLifetime.Scoped => ServiceDescriptor.Scoped<TInterface, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceLifetime.Transient => ServiceDescriptor.Transient<TInterface, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            _ => throw new ArgumentOutOfRangeException(nameof(serviceLifetime), serviceLifetime, null),
        };
    }
}

public abstract record ServiceSource(ServiceLifetime ServiceLifetime, Type ImplementationType)
{
    public abstract ServiceDescriptor Describe();
}

public record InstanceServiceSource<TInstance>(TInstance Instance) : ServiceSource(ServiceLifetime.Singleton, typeof(TInstance))
where TInstance : class
{
    public override ServiceDescriptor Describe() =>
        ServiceDescriptor.Singleton(Instance);
}

public record TypeServiceSource<TType>(ServiceLifetime ServiceLifetime) : ServiceSource(ServiceLifetime, typeof(TType))
{
    public override ServiceDescriptor Describe() =>
        ServiceDescriptor.Describe(ImplementationType, ImplementationType, ServiceLifetime);
}

public record ReferenceServiceSource<TSource, TTarget>(ServiceLifetime ServiceLifetime) : ServiceSource(ServiceLifetime, typeof(TTarget))
where TTarget : class
where TSource : class, TTarget
{
    public override ServiceDescriptor Describe() =>
        ServiceLifetime switch {
            ServiceLifetime.Singleton => ServiceDescriptor.Singleton<TTarget, TSource>(sp => sp.GetRequiredService<TSource>()),
            ServiceLifetime.Scoped => ServiceDescriptor.Scoped<TTarget, TSource>(sp => sp.GetRequiredService<TSource>()),
            ServiceLifetime.Transient => ServiceDescriptor.Transient<TTarget, TSource>(sp => sp.GetRequiredService<TSource>()),
            _ => throw new ArgumentOutOfRangeException(nameof(ServiceLifetime), ServiceLifetime, null),
        };
}

public class ServiceDefinition
{
    private readonly List<IInterfaceDefinition> _interfaces = [];

    public ServiceDefinition(
        DeclarationPlace declarationPlace,
        ServiceSource serviceSource,
        List<IInterfaceDefinition> interfaces
    )
    {
        DeclarationPlace = declarationPlace;
        ServiceSource = serviceSource;

        ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationPlace, ImplementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationPlace, ImplementationType);

        foreach (var interfaceDefinition in interfaces)
            AddInterface(interfaceDefinition);
    }

    public DeclarationPlace DeclarationPlace { get; }
    public ServiceSource ServiceSource { get; }
    public ServiceLifetime ServiceLifetime => ServiceSource.ServiceLifetime;
    public Type ImplementationType => ServiceSource.ImplementationType;

    public IReadOnlyCollection<IInterfaceDefinition> Interfaces => _interfaces;

    public void AddInterface(IInterfaceDefinition interfaceDefinition)
    {
        if (ImplementationType != interfaceDefinition.ImplementationType)
            throw new InternalDslException(DeclarationPlace, $"{ImplementationType.Name} does not match");

        ThrowHelper.ThrowIfImplementationTypeInNotDerivedFromInterface(DeclarationPlace, ImplementationType, interfaceDefinition.InterfaceType);

        _interfaces.Add(interfaceDefinition);
    }
}

public class DecoratorDefinition
{
    public DecoratorDefinition(
        DeclarationPlace declarationPlace,
        int orderBy,
        Type type,
        Type implementationType
    )
    {
        ThrowHelper.ThrowIfImplementationTypeInNotDerivedFromInterface(declarationPlace, implementationType, type);
        ThrowHelper.ThrowIfDecoratorDoesNotContainWrappingConstructorParameter(declarationPlace, implementationType, type);
        ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationPlace, implementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationPlace, implementationType);

        DeclarationPlace = declarationPlace;
        OrderBy = orderBy;
        WrappingType = type;
        ImplementationType = implementationType;
    }

    public DeclarationPlace DeclarationPlace { get; }

    public int OrderBy { get; }

    public Type WrappingType { get; }
    public Type ImplementationType { get; }
}

internal class ThrowHelper
{
    public static void ThrowIfImplementationTypeInNotDerivedFromInterface(DeclarationPlace declarationPlace, Type implementationType, Type interfaceType)
    {
        if (!implementationType.IsAssignableTo(interfaceType))
            throw new InternalDslException(declarationPlace, $"{implementationType} does not implement {interfaceType.Name}");
    }

    public static void ThrowIfImplementationTypeIsAbstractOrInterface(DeclarationPlace declarationPlace, Type implementationType)
    {
        return;
        if (implementationType.IsAbstract || implementationType.IsInterface)
            throw new InternalDslException(declarationPlace, $"{implementationType} cannot be abstract/interface");
    }

    public static void ThrowIfImplementationTypeIsOpenGeneric(DeclarationPlace declarationPlace, Type implementationType)
    {
        if (implementationType.IsGenericTypeDefinition)
            throw new InternalDslException(declarationPlace, $"{implementationType} cannot be open generic");
    }

    public static void ThrowIfDecoratorDoesNotContainWrappingConstructorParameter(DeclarationPlace declarationPlace, Type implementationType, Type wrappingType)
    {
        var hasValidCtor = implementationType
            .GetConstructors()
            .Any(c => c
                .GetParameters()
                .Count(p => p.ParameterType.IsAssignableFrom(wrappingType)) == 1
            );

        if (!hasValidCtor)
            throw new InternalDslException(declarationPlace, $"{implementationType} must have a single constructor with one wrapping parameter {wrappingType}");
    }
}
