namespace Ukinee.Ddd.DependencyInjection.Core;

public enum DiagnosticSeverity
{
    Debug = 0,
    Information = 1,
    Warning = 2,
    Error = 3,
}

public interface IDiagnosticSink
{
    void Report(IDiagnostic diagnostic);
}

public interface IDiagnostic
{
    public DiagnosticSeverity Severity { get; }

    public object Source { get; }

    public string Format(IndentationHelper helper);
}

public class GeneralDiagnostic : IDiagnostic
{
    private readonly string _message;

    public GeneralDiagnostic(DiagnosticSeverity severity, object source, string message)
    {
        _message = message;
        Severity = severity;
        Source = source;
    }

    public DiagnosticSeverity Severity { get; }
    public object Source { get; }

    public string Format(IndentationHelper helper)
    {
        return _message;
    }
}

public class IndentationHelper
{
    public string Indentation { get; init; } = "  ";
    public int Count { get; private set; }

    public string Increase()
    {
        Count++;

        return GetIndentation();
    }

    public string Decrease()
    {
        if (Count == 0)
            throw new InvalidOperationException("Indentation underflow.");

        Count--;

        return GetIndentation();
    }

    public string GetIndentation() =>
        string.Concat(Enumerable.Repeat(Indentation, Count));
}
