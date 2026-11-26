using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.DependencyInjection.Core;

public record struct DeclarationPlace(string FilePath, int LineNumber);
public record DeclaredService(ServiceDescriptor ServiceDescriptor, DeclarationPlace DeclarationPlace);
