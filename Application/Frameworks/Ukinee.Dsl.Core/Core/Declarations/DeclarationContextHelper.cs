using System.Text;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Dsl.Core.Declarations;

public static class DeclarationContextHelper
{
    public static string StackToString(Stack<DeclarationContext> declarationContexts)
    {
        var declarationPlace = declarationContexts.Peek().DeclarationPlace;

        if (declarationContexts.Any(e => e.DeclarationPlace.FilePath != declarationPlace.FilePath))
            return string.Join(" | ", declarationContexts.Reverse());

        var builder = new StringBuilder();

        var fileName = Path.GetFileName(declarationPlace.FilePath);

        builder.Append(fileName);
        builder.Append(' ');
        builder.AppendJoin(" -> ", declarationContexts.Reverse().Select(e => e.ToShortString()));

        return builder.ToString();
    }
    
    public static string ListToString(IReadOnlyCollection<DeclarationContext> declarationContexts)
    {
        var declarationPlace = declarationContexts.First().DeclarationPlace;

        if (declarationContexts.Any(e => e.DeclarationPlace.FilePath != declarationPlace.FilePath))
            return string.Join(" | ", declarationContexts);

        var builder = new StringBuilder();

        var fileName = Path.GetFileName(declarationPlace.FilePath);

        builder.Append(fileName);
        builder.Append(' ');
        builder.AppendJoin(" | ", declarationContexts.Select(e => e.ToShortString()));

        return builder.ToString();
    }
}
