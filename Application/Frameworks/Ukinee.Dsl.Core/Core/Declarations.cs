using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.DependencyInjection.Core;

public record DeclarationPlace(string Method, string FilePath, int LineNumber);

public interface IDeclaredService
{
    public void Register(IServiceCollection services);
}

public record DeclaredService(DeclarationPlace DeclarationPlace, ServiceDescriptor ServiceDescriptor) : IDeclaredService
{
    public void Register(IServiceCollection services)
    {
        services.Add(ServiceDescriptor);
    }
}
