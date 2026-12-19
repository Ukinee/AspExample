using System.Text;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Declarations;

public static class DescriberHelper
{
    public const string Indentation = "    "; 
    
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

    public static string DeclarationsToString(IReadOnlyCollection<DeclarationContext> declarationContexts)
    {
        return DeclarationsToString(declarationContexts, " | ", "");
    }
    
    public static string DeclarationsToString(IReadOnlyCollection<DeclarationContext> declarationContexts, string separator, string indentation)
    {
        var declarationPlace = declarationContexts.First().DeclarationPlace;

        if (declarationContexts.Any(e => e.DeclarationPlace.FilePath != declarationPlace.FilePath))
            return string.Join(separator, declarationContexts.Select(e => $"{indentation}{e.ToString()}"));

        var builder = new StringBuilder();

        var fileName = Path.GetFileName(declarationPlace.FilePath);

        builder.Append(fileName);
        builder.Append(' ');
        builder.AppendJoin(separator, declarationContexts.Select(e => $"{indentation}{e.ToShortString()}"));

        return builder.ToString();
    }

    public static string DeclaredToString<TNode>(IReadOnlyCollection<TNode> nodes, string indentation, Func<TNode, string> descriptionFactory)
    where TNode : IDeclared
    {
        var declarationPlace = nodes.First().DeclarationContext.DeclarationPlace;

        if (nodes.Any(e => e.DeclarationContext.DeclarationPlace.FilePath != declarationPlace.FilePath))
            return string.Join(Environment.NewLine, nodes.Select(n => $"{indentation}{n.DeclarationContext.ToString()}: {descriptionFactory(n)}"));

        var builder = new StringBuilder();

        var fileName = Path.GetFileName(declarationPlace.FilePath);

        builder.Append(indentation);
        builder.Append(fileName);
        builder.AppendLine(":");
        builder.AppendJoin(Environment.NewLine, nodes.Select(n => $"{indentation}{descriptionFactory(n)}"));

        return builder.ToString();
    }

    public static string ServiceWithInterfaces(ServiceDefinition service)
    {
        return ServiceWithInterfaces(service, TypeName);
    }

    public static string ServiceWithInterfaces(ServiceDefinition service, Func<Type, string> nameFactory)
    {
        var initial = $"{nameFactory(service.ImplementationType)}";

        if (service.Interfaces.Count == 0)
            return initial;

        initial += " : ";

        return initial + string.Join(", ", service.Interfaces.Select(i => nameFactory(i.InterfaceType)));
    }
    
    public static string TypeName(Type type)
    {
        if (type.IsGenericType == false)
            return type.Name;

        var name = type.Name[..type.Name.IndexOf('`')];

        var arguments = type.GetGenericArguments();
        
        return $"{name}<{string.Join(", ", arguments.Select(TypeName))}>";
    }
}
