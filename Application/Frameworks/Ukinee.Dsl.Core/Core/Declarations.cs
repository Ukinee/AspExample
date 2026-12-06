using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.DependencyInjection.Core;

public readonly record struct DeclarationPlace(string Method, string FilePath, int LineNumber)
{
    public override string ToString()
    {
        var fileName = Path.GetFileName(FilePath);

        return $"{{{fileName}:{LineNumber}:{Method}}}";
    }
}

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
