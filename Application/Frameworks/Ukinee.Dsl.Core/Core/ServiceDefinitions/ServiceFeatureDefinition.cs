using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;
using Ukinee.Dsl.Core.Utils;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Dsl.Core.ServiceDefinitions;

public class ServiceFeatureDefinition : INode
{
    private ServiceFeatureDefinition(string key, DeclarationContext declarationContext)
    {
        Key = key;
        DeclarationContext = declarationContext;
    }

    public string Key { get; }
    public DeclarationContext DeclarationContext { get; }
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.EntityModuleFeatureServices;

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

        if (!visitor.VisitableVisitorNodeTypes.HasFlagFast(VisitorNodeTypes.EntityModuleFeatureServices))
        {
            builder.AppendLine();

            return;
        }

        builder.AppendLine();

        Func<Type, string> nameFactory = visitor.VisitorViewOptions.HasFlagFast(VisitorViewOptions.ServiceGenericArguments)
            ? DescriberHelper.TypeName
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

    public static string ServiceWithInterfaces(ServiceDefinition service, Func<Type, string> nameFactory)
    {
        var initial = $"{nameFactory(service.ImplementationType)}";

        if (service.Interfaces.Count == 0)
            return initial;

        initial += " : ";

        return initial + string.Join(", ", service.Interfaces.Select(i => nameFactory(i.InterfaceType)));
    }
}