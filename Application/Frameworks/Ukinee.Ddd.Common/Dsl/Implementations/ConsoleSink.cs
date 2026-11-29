using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public class ConsoleSink : IDiagnosticSink
{
    private readonly IndentationHelper _helper;
    private readonly DiagnosticSeverity _minLevel;

    public ConsoleSink(IndentationHelper helper, DiagnosticSeverity minLevel = DiagnosticSeverity.Information)
    {
        _helper = helper;
        _minLevel = minLevel;
    }

    public void Report(IDiagnostic diagnostic)
    {
        if (diagnostic.Severity < _minLevel)
            return;

        var text = diagnostic.Format(_helper);

        Console.WriteLine(text);
    }
}
