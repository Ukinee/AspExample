using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public class ConsoleSink(DiagnosticSeverity minLevel = DiagnosticSeverity.Information) : IDiagnosticSink
{
    public void Report(IDiagnostic diagnostic)
    {
        if (diagnostic.Severity < minLevel)
            return;

        var text = diagnostic.Format();

        var oldColor = Console.ForegroundColor;

        var color = diagnostic.Severity switch {
            DiagnosticSeverity.Debug => ConsoleColor.DarkGray,
            DiagnosticSeverity.Information => ConsoleColor.Green,
            DiagnosticSeverity.Warning => ConsoleColor.Yellow,
            DiagnosticSeverity.Error => ConsoleColor.Red,
            _ => throw new ArgumentOutOfRangeException(),
        };

        var codePrefix = $"[{diagnostic.Severity.ToString()}] Diagnostic : {diagnostic.Code} | ";

        Console.ForegroundColor = color;
        Console.Write(codePrefix);
        Console.ForegroundColor = oldColor;

        Console.WriteLine(text);
    }

    public void Flush() { }
}
