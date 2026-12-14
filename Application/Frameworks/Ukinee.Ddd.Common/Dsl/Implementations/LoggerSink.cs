using Microsoft.Extensions.Logging;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public sealed class LoggerSink : IDiagnosticSink
{
    private readonly ILogger _logger;
    private readonly DiagnosticSeverity _minLevel;

    public LoggerSink(ILogger logger, DiagnosticSeverity minLevel = DiagnosticSeverity.Information)
    {
        _logger = logger;
        _minLevel = minLevel;
    }

    public void Report(IDiagnostic diagnostic)
    {
        if (diagnostic.Severity < _minLevel)
            return;

        var logLevel = diagnostic.Severity switch {
            DiagnosticSeverity.Debug => LogLevel.Debug,
            DiagnosticSeverity.Information => LogLevel.Information,
            DiagnosticSeverity.Warning => LogLevel.Warning,
            DiagnosticSeverity.Error => LogLevel.Error,
            _ => throw new ArgumentOutOfRangeException(),
        };

        var text = diagnostic.Format();

        _logger.Log(logLevel, text);
    }

    public void Flush() { }
}
