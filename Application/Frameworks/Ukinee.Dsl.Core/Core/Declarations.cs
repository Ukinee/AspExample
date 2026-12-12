using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Dsl.Core.Core;

public readonly record struct DeclarationPlace(string Method, string FilePath, int LineNumber)
{
    public override string ToString()
    {
        var fileName = Path.GetFileName(FilePath);

        return $"{{{fileName}:{LineNumber}:{Method}}}";
    }
}

public readonly record struct FeatureInformation(string Key);
public readonly record struct DeclarationContext(DeclarationPlace declarationContext, FeatureInformation? Feature);

public interface IDeclaredService
{
    public void Register(IServiceCollection services);
}

public record DeclaredService(DeclarationContext DeclarationContext, ServiceDescriptor ServiceDescriptor) : IDeclaredService
{
    public void Register(IServiceCollection services)
    {
        services.Add(ServiceDescriptor);
    }
}
