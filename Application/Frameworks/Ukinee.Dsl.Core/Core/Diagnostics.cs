namespace Ukinee.Dsl.Core.Core;

public enum DiagnosticSeverity
{
    Debug = 0,
    Information = 1,
    Warning = 2,
    Error = 3,
}

public interface IStructuredSink
{
    void Report(string indentation, IDiagnostic diagnostic);
    void Show(string indentation, IStructuredView view);
    void Flush();
}

public interface IDiagnostic : IStructuredView
{
    public DiagnosticSeverity Severity { get; }
    public INode Source { get; }
    public string Code { get; }
}

public interface IStructuredView
{
    public string Format(string indentation);
}

public class FuncStructuredView(Func<string, string> factory) : IStructuredView
{
    public string Format(string indentation) =>
        factory(indentation);
}