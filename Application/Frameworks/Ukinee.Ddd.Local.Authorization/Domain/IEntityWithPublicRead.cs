namespace Ukinee.Ddd.Local.Authorization.Domain;

public interface IEntityWithPublicRead<out TSelf>
{
    public bool IsAvailableForPublicRead { get; }

    public TSelf OpenPublicRead();
    public TSelf ClosePublicRead();
}
