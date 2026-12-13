using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Dsl.Core.Core;

public class ServiceFeatureDefinition : INode
{
    private ServiceFeatureDefinition(string key, DeclarationContext declarationContext)
    {
        Key = key;
        DeclarationContext = declarationContext;
    }

    public string Key { get; }
    public DeclarationContext DeclarationContext { get; }

    public static ServiceFeatureDefinition Create(string key, DeclarationContext declarationContext)
    {
        return new ServiceFeatureDefinition(key, declarationContext);
    }

    public List<ServiceDefinition> Services { get; } = [];
    public List<DecoratorDefinition> Decorators { get; } = [];

    public IEnumerable<DeclaredService> Compile()
    {
        foreach (var service in Services)
        {
            var descriptor = service.ServiceSource.Describe();

            yield return ApplyDecorators(
                new DeclaredService(
                    service.DeclarationContext,
                    descriptor
                )
            );

            foreach (var interfaceDefinition in service.Interfaces)
            {
                yield return ApplyDecorators(
                    new DeclaredService(
                        service.DeclarationContext,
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

    public string ToStructuredString(TraversalContext context)
    {
        var builder = new StringBuilder();

        builder.Append($"{context.Indentation}{Key}");

        if (!context.StructuredViewOptions.HasFlagFast(StructuredViewOptions.StructuredServices))
        {
            return builder.ToString();
        }

        builder.AppendLine(" :");

        foreach (var serviceDefinition in Services)
            builder.Append(DescribeService(context, serviceDefinition));

        return builder.ToString();
    }

    private string DescribeService(TraversalContext context, ServiceDefinition service)
    {
        var indentation = context.Indentation;

        var matching = Decorators
            .Where(d => d.WrappingType == service.ImplementationType || service.Interfaces.Any(i => i.InterfaceType == d.WrappingType))
            .ToList();

        if (matching.Count == 0)
            return $"{indentation} - {service.ServiceLifetime} {ServiceWithInterfaces(service)}{Environment.NewLine}";

        var lookup = matching.ToLookup(x => x.WrappingType);

        var builder = new StringBuilder();
        var nextIndentation = $"{indentation}{context.SingleIndentation}";

        builder.AppendLine($"{indentation} - {service.ServiceLifetime} {ServiceWithInterfaces(service)}");

        foreach (var grouping in lookup)
        {
            var initial = $"{grouping.Key.Name}";

            string decoratorDescription = grouping
                .OrderBy(d => d.OrderBy)
                .Aggregate(initial, (current, decorator) => $"({current}) {decorator.ImplementationType.Name}");

            builder.AppendLine($"{nextIndentation} + ({decoratorDescription})");
        }

        return builder.ToString();
    }

    private static string ServiceWithInterfaces(ServiceDefinition service)
    {
        var initial = $"{service.ImplementationType.Name}";

        if (service.Interfaces.Count == 0)
            return initial;

        initial += " : ";

        return initial + string.Join(", ", service.Interfaces.Select(i => i.InterfaceType.Name));
    }

    private void Report(TraversalContext context)
    {
        var servicesTypes = Services
            .SelectMany(s => s.Interfaces.Select(i => i.InterfaceType).Prepend(s.ImplementationType))
            .ToList();

        var hangingDecorators = Decorators
            .Where(decorator => !servicesTypes.Contains(decorator.WrappingType))
            .ToList();

        if (hangingDecorators.Count > 0)
            context.Report(new HangingDecoratorDiagnostic(this, hangingDecorators));

        var duplicatingOrderByDecorators = Decorators
            .GroupBy(d => (d.WrappingType, d.OrderBy))
            .Where(g => g.Count() > 1)
            .SelectMany(pairing => pairing)
            .ToList();

        if (duplicatingOrderByDecorators.Count > 0)
            context.Report(new DuplicateOrderByDecoratorsDiagnostic(this, duplicatingOrderByDecorators));

        var duplicatingDecorators = Decorators
            .GroupBy(d => (d.ImplementationType, d.WrappingType))
            .Where(g => g.Count() > 1)
            .SelectMany(pairing => pairing)
            .ToList();

        if (duplicatingDecorators.Count > 0)
            context.Report(new DuplicateDecoratorsDiagnostic(this, duplicatingDecorators));

        var registeredIgnoredTypes = Services
            .Where(service => service
                .Interfaces
                .Select(i => i.InterfaceType)
                .Any(context.Policy.IsIgnored)
            )
            .ToList();

        foreach (var ignoredDefinition in registeredIgnoredTypes)
            context.Report(new IgnoredInterfacesRegisteredDiagnostic(this, ignoredDefinition));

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
            .Where(pair => !context.Policy.AllowsMultiple(pair.Key.InterfaceType))
            .ToLookup(x => x.Key, x => x.Element, interfaceEqualityComparer)
            .Where(e => e.Count() > 1)
            .ToList();

        if (duplicatingServices.Count > 0)
            context.Report(new DuplicateServices(this, duplicatingServices));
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
    public InterfaceDefinition(DeclarationContext declarationContext)
    {
        ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationContext, ImplementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationContext, ImplementationType);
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
        DeclarationContext declarationContext,
        ServiceSource serviceSource,
        List<IInterfaceDefinition> interfaces
    )
    {
        DeclarationContext = declarationContext;
        ServiceSource = serviceSource;

        // ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationContext, ImplementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationContext, ImplementationType);

        foreach (var interfaceDefinition in interfaces)
            AddInterface(interfaceDefinition);
    }

    public DeclarationContext DeclarationContext { get; }
    public ServiceSource ServiceSource { get; }
    public ServiceLifetime ServiceLifetime => ServiceSource.ServiceLifetime;
    public Type ImplementationType => ServiceSource.ImplementationType;

    public IReadOnlyCollection<IInterfaceDefinition> Interfaces => _interfaces;

    public void AddInterface(IInterfaceDefinition interfaceDefinition)
    {
        if (ImplementationType != interfaceDefinition.ImplementationType)
            throw new InternalDslException(DeclarationContext, $"{ImplementationType.Name} does not match");

        ThrowHelper.ThrowIfImplementationTypeInNotDerivedFromInterface(DeclarationContext, ImplementationType, interfaceDefinition.InterfaceType);

        _interfaces.Add(interfaceDefinition);
    }
}

public class DecoratorDefinition
{
    public DecoratorDefinition(
        DeclarationContext declarationContext,
        int orderBy,
        Type type,
        Type implementationType
    )
    {
        ThrowHelper.ThrowIfImplementationTypeInNotDerivedFromInterface(declarationContext, implementationType, type);
        ThrowHelper.ThrowIfDecoratorDoesNotContainWrappingConstructorParameter(declarationContext, implementationType, type);
        ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationContext, implementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationContext, implementationType);

        DeclarationContext = declarationContext;
        OrderBy = orderBy;
        WrappingType = type;
        ImplementationType = implementationType;
    }

    public DeclarationContext DeclarationContext { get; }

    public int OrderBy { get; }

    public Type WrappingType { get; }
    public Type ImplementationType { get; }
}

internal class ThrowHelper
{
    public static void ThrowIfImplementationTypeInNotDerivedFromInterface(DeclarationContext declarationContext, Type implementationType, Type interfaceType)
    {
        if (!implementationType.IsAssignableTo(interfaceType))
            throw new InternalDslException(declarationContext, $"{implementationType} does not implement {interfaceType.Name}");
    }

    public static void ThrowIfImplementationTypeIsAbstractOrInterface(DeclarationContext declarationContext, Type implementationType)
    {
        if (implementationType.IsAbstract || implementationType.IsInterface)
            throw new InternalDslException(declarationContext, $"{implementationType} cannot be abstract/interface");
    }

    public static void ThrowIfImplementationTypeIsOpenGeneric(DeclarationContext declarationContext, Type implementationType)
    {
        if (implementationType.IsGenericTypeDefinition)
            throw new InternalDslException(declarationContext, $"{implementationType} cannot be open generic");
    }

    public static void ThrowIfDecoratorDoesNotContainWrappingConstructorParameter(DeclarationContext declarationContext, Type implementationType, Type wrappingType)
    {
        var hasValidCtor = implementationType
            .GetConstructors()
            .Any(c => c
                .GetParameters()
                .Count(p => p.ParameterType.IsAssignableFrom(wrappingType)) == 1
            );

        if (!hasValidCtor)
            throw new InternalDslException(declarationContext, $"{implementationType} must have a single constructor with one wrapping parameter {wrappingType}");
    }
}
