using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Dsl.Core;

public sealed class RegistrationContext
{
    internal Dictionary<Type, DeclaredService> Registered { get; } = new();
}

public sealed class RegistrationPolicy
{
    private readonly RegistrationContext _context;

    private readonly HashSet<Type> _ignored = new();
    private readonly HashSet<Type> _multiple = new();

    public RegistrationPolicy(RegistrationContext context, bool validateMultiple)
    {
        _context = context;
        ValidateMultiple = validateMultiple;
    }

    public RegistrationPolicy() : this(new RegistrationContext(), true) { }
    public RegistrationPolicy(RegistrationContext context) : this(context, true) { }

    public bool ValidateMultiple { get; }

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

    public void Register(IServiceCollection services, IEnumerable<DeclaredService> descriptors)
    {
        foreach (var declaredService in descriptors)
        {
            var descriptor = declaredService.ServiceDescriptor;

            if (IsIgnored(descriptor.ServiceType))
                continue;

            if (descriptor.ServiceType == descriptor.ImplementationType)
            {
                if (services.All(d => d.ServiceType != descriptor.ServiceType))
                    services.Add(descriptor);

                continue;
            }

            if (!ValidateMultiple || AllowsMultiple(descriptor.ServiceType))
            {
                services.Add(descriptor);

                continue;
            }

            var existing = services.FirstOrDefault(d => d.ServiceType == descriptor.ServiceType);

            if (existing is not null)
            {
                ThrowCollision(declaredService, existing);
            }

            services.Add(descriptor);
            _context.Registered.Add(descriptor.ServiceType, declaredService);
        }
    }

    [DoesNotReturn]
    private void ThrowCollision(DeclaredService newService, ServiceDescriptor existing)
    {
        var serviceType = existing.ServiceType;

        var existingDeclared = _context.Registered.GetValueOrDefault(existing.ServiceType);

        var newServiceDescription = Describe(newService);
        var existingDescription = existingDeclared is null ? Describe(existing) : Describe(existingDeclared);

        throw new InvalidOperationException(
            $"Service '{DescriberHelper.TypeName(serviceType)}' is registered more than once.\n" +
            $"  existing: {existingDescription}\n" +
            $"  new:      {newServiceDescription}"
        );
    }

    private static string Describe(DeclaredService d) =>
        $"{DescribeDescriptor(d.ServiceDescriptor)} registered at {d.DeclarationContext.ToString()}";

    private static string Describe(ServiceDescriptor d) =>
        $"{DescribeDescriptor(d)} registered outside DSL or by different policy";

    private static string DescribeDescriptor(ServiceDescriptor d) =>
        $"{DescriberHelper.TypeName(d.ServiceType)} -> " + (d.ImplementationType?.Name ?? (d.ImplementationFactory is not null ? "<factory>" : "<instance>"));

    private static bool Matches(HashSet<Type> set, Type type)
    {
        if (set.Contains(type))
            return true;

        return type.IsGenericType && set.Contains(type.GetGenericTypeDefinition());
    }
}
