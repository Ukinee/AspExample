using System.Text;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Diagnostics;

public class DuplicateServices : IDiagnostic
{
    private readonly ServiceFeatureDefinition _serviceFeatureDefinition;
    private readonly IReadOnlyList<IGrouping<IInterfaceDefinition, ServiceDefinition>> _duplicatingServices;

    public DuplicateServices(ServiceFeatureDefinition serviceDslNode, IReadOnlyList<IGrouping<IInterfaceDefinition, ServiceDefinition>> duplicatingServices)
    {
        _serviceFeatureDefinition = serviceDslNode;
        _duplicatingServices = duplicatingServices;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => _serviceFeatureDefinition;
    public string Code => ServiceDiagnosticsCodes.DuplicateServices;

    public string Format()
    {
        var indentation = DescriberHelper.Indentation;
        var doubleIndentation = $"{indentation}{indentation}";

        var builder = new StringBuilder();

        builder.AppendLine($"{nameof(ServiceFeatureDefinition)} with key '{_serviceFeatureDefinition.Key}' contains multiple service for one resolving type:");

        foreach (var grouping in _duplicatingServices)
        {
            var key = grouping.Key;
            var name = DescriberHelper.TypeName(key.InterfaceType);

            builder.AppendLine($"{indentation}{name}:");

            var descriptions = DescriberHelper.DeclaredToString(
                grouping.Select(d => d).ToList(),
                doubleIndentation,
                d => $"{DescriberHelper.ServiceWithInterfaces(d)} "
            );

            builder.AppendLine(descriptions);
        }

        return builder.ToString();
    }
}
