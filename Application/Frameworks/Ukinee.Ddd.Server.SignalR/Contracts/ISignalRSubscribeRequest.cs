namespace Ukinee.Ddd.Server.SignalR.Contracts;

public interface ISignalRSubscribeRequest
{
    public Guid Identifier { get; init; }
}
