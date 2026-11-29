using Microsoft.Extensions.Logging;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Implementations;

public sealed class LoggerSink : IDiagnosticSink
{
    private readonly ILogger _logger;
    private readonly IndentationHelper _helper;
    private readonly DiagnosticSeverity _minLevel;

    public LoggerSink(ILogger logger, IndentationHelper helper, DiagnosticSeverity minLevel = DiagnosticSeverity.Information)
    {
        _logger = logger;
        _helper = helper;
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

        var text = diagnostic.Format(_helper);

        _logger.Log(logLevel, text);
    }
}
