using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Dsl.Core.Core.Visitors;

public class DslDiagnosticVisitor(
    IDiagnosticSink diagnosticSink,
    RegistrationPolicy policy,
    VisitorNodeTypes visitableVisitorNodeTypes
) : DslVisitorBase(visitableVisitorNodeTypes)
{
    public RegistrationPolicy Policy { get; } = policy;

    public void Report(IDiagnostic diagnostic)
    {
        diagnosticSink.Report(diagnostic);
    }

    protected override void VisitInternal(INode node)
    {
        node.Accept(this);
    }
}