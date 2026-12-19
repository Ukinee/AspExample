using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Dsl.Core.Declarations;

public readonly record struct DeclarationPlace(string Method, string FilePath, int LineNumber)
{
    public override string ToString()
    {
        var fileName = Path.GetFileName(FilePath);

        return $"{{{fileName}:{LineNumber}:{Method}}}";
    }
    
    public  string ToShortString()
    {
        return $"{LineNumber}:{Method}";
    }
}

public readonly record struct FeatureInformation(string Key)
{
    public override string ToString()
    {
        return $"{{Feature: {Key}}}";
    }

    // public static implicit operator FeatureInformation(string key)
    // {
    //     return new FeatureInformation(key);
    // }
}
public readonly record struct DeclarationContext(DeclarationPlace DeclarationPlace, FeatureInformation? Feature)
{
    public override string ToString()
    {
        return $"{DeclarationPlace.ToString()}:{Feature.ToString() ?? "{Feature: null}"}";
    }

    public string ToShortString()
    {
        return $"{DeclarationPlace.ToShortString()}:{Feature?.Key ?? "null"}";
    }
}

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
