using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public class ConsoleSink(DiagnosticSeverity minLevel = DiagnosticSeverity.Information) : IStructuredSink
{
    public void Report(string indentation, IDiagnostic diagnostic)
    {
        if (diagnostic.Severity < minLevel)
            return;

        var text = diagnostic.Format(indentation);

        var oldColor = Console.ForegroundColor;

        var color = diagnostic.Severity switch {
            DiagnosticSeverity.Debug => ConsoleColor.DarkGray,
            DiagnosticSeverity.Information => ConsoleColor.Green,
            DiagnosticSeverity.Warning => ConsoleColor.Yellow,
            DiagnosticSeverity.Error => ConsoleColor.Red,
            _ => throw new ArgumentOutOfRangeException(),
        };

        var codePrefix = $"{indentation} - [{diagnostic.Severity.ToString()[..4]}] Diagnostic : {diagnostic.Code}";

        Console.ForegroundColor = color;
        Console.Write(codePrefix);
        Console.ForegroundColor = oldColor;

        Console.WriteLine(text);
    }

    public void Show(string indentation, IStructuredView view)
    {
        var text = view.Format(indentation);
        
        Console.WriteLine(text);
    }

    public void Flush() { }
}
