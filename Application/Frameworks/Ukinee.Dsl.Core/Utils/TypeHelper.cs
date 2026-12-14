namespace Ukinee.Dsl.Core.Utils;

internal static class TypeHelper
{
    public static string GetName(Type type)
    {
        if (type.IsGenericType == false)
            return type.Name;

        var name = type.Name[..type.Name.IndexOf('`')];

        var arguments = type.GetGenericArguments();
        
        return $"{name}<{string.Join(", ", arguments.Select(GetName))}>";
    }
}
