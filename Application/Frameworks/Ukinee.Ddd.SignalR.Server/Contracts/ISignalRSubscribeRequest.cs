namespace Ukinee.Ddd.SignalR.Server.Contracts;

public interface ISignalRSubscribeRequest
{
    public Guid Identifier { get; init; }
}
