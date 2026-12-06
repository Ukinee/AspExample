namespace Ukinee.Ddd.Server.Storage.Authorization.Contracts;

public interface IEntityWithPublicRead<out TSelf>
{
    public bool IsAvailableForPublicRead { get; }

    public TSelf OpenPublicRead();
    public TSelf ClosePublicRead();
}
