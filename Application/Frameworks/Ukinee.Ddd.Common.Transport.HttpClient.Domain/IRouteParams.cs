namespace Ukinee.Ddd.Common.Transport.HttpClient.Domain;

public interface IRouteParams
{
    public static abstract string RouteTemplate { get; }
    
    public string GetPath();
}
