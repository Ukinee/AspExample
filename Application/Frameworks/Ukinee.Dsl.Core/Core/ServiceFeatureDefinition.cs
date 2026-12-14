using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Utils;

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
    public NodeTypes NodeType => NodeTypes.EntityModuleFeatureServices;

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

    public void Accept(DslDiagnosticVisitor visitor)
    {
        var servicesTypes = Services
            .SelectMany(s => s.Interfaces.Select(i => i.InterfaceType).Prepend(s.ImplementationType))
            .ToList();

        var hangingDecorators = Decorators
            .Where(decorator => !servicesTypes.Contains(decorator.WrappingType))
            .ToList();

        if (hangingDecorators.Count > 0)
            visitor.Report(new HangingDecoratorDiagnostic(this, hangingDecorators));

        var duplicatingOrderByDecorators = Decorators
            .GroupBy(d => (d.WrappingType, d.OrderBy))
            .Where(g => g.Count() > 1)
            .SelectMany(pairing => pairing)
            .ToList();

        if (duplicatingOrderByDecorators.Count > 0)
            visitor.Report(new DuplicateOrderByDecoratorsDiagnostic(this, duplicatingOrderByDecorators));

        var duplicatingDecorators = Decorators
            .GroupBy(d => (d.ImplementationType, d.WrappingType))
            .Where(g => g.Count() > 1)
            .SelectMany(pairing => pairing)
            .ToList();

        if (duplicatingDecorators.Count > 0)
            visitor.Report(new DuplicateDecoratorsDiagnostic(this, duplicatingDecorators));

        var registeredIgnoredTypes = Services
            .Where(service => service
                .Interfaces
                .Select(i => i.InterfaceType)
                .Any(visitor.Policy.IsIgnored)
            )
            .ToList();

        foreach (var ignoredDefinition in registeredIgnoredTypes)
            visitor.Report(new IgnoredInterfacesRegisteredDiagnostic(this, ignoredDefinition));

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
            .Where(pair => !visitor.Policy.AllowsMultiple(pair.Key.InterfaceType))
            .ToLookup(x => x.Key, x => x.Element, interfaceEqualityComparer)
            .Where(e => e.Count() > 1)
            .ToList();

        if (duplicatingServices.Count > 0)
            visitor.Report(new DuplicateServices(this, duplicatingServices));
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        var builder = visitor.Builder;

        builder.Append($"{visitor.Indentation}{Key}");

        if (!visitor.VisitableNodeTypes.HasFlagFast(NodeTypes.EntityModuleFeatureServices))
        {
            builder.AppendLine();

            return;
        }

        builder.AppendLine();

        Func<Type, string> nameFactory = visitor.VisitorViewOptions.HasFlagFast(VisitorViewOptions.ServiceGenericArguments)
            ? TypeHelper.GetName
            : type => type.Name;

        foreach (var serviceDefinition in Services)
            DescribeService(visitor, serviceDefinition, nameFactory);

        builder.AppendLine();
    }

    private void DescribeService(DslDebugViewVisitor visitor, ServiceDefinition service, Func<Type, string> nameFactory)
    {
        var indentation = visitor.Indentation;

        var matching = Decorators
            .Where(d => d.WrappingType == service.ImplementationType || service.Interfaces.Any(i => i.InterfaceType == d.WrappingType))
            .ToList();

        if (matching.Count == 0)
        {
            visitor.Builder.AppendLine($"{indentation} - {service.ServiceLifetime} {ServiceWithInterfaces(service, nameFactory)}");

            return;
        }

        var lookup = matching.ToLookup(x => x.WrappingType);

        var builder = visitor.Builder;
        var nextIndentation = $"{indentation}{visitor.SingleIndentation}";

        builder.AppendLine($"{indentation} - {service.ServiceLifetime} {ServiceWithInterfaces(service, nameFactory)}");

        foreach (var grouping in lookup)
        {
            var initial = $"{nameFactory(grouping.Key)}";

            var decoratorDescription = grouping
                .OrderBy(d => d.OrderBy)
                .Aggregate(initial, (current, decorator) => $"({current}) {nameFactory(decorator.ImplementationType)}");

            builder.AppendLine($"{nextIndentation} + ({decoratorDescription})");
        }
    }

    private static string ServiceWithInterfaces(ServiceDefinition service, Func<Type, string> nameFactory)
    {
        var initial = $"{nameFactory(service.ImplementationType)}";

        if (service.Interfaces.Count == 0)
            return initial;

        initial += " : ";

        return initial + string.Join(", ", service.Interfaces.Select(i => nameFactory(i.InterfaceType)));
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
