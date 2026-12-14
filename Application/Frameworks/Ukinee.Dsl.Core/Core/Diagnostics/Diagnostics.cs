namespace Ukinee.Dsl.Core.Core.Diagnostics;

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
    void Flush();
}

public interface IDiagnostic
{
    public DiagnosticSeverity Severity { get; }
    public INode Source { get; }
    public string Code { get; }

    public string Format();
}
