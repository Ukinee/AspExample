namespace Ukinee.Ddd.Common.SignalR;

public interface ISignalRSubscribeRequest
{
    public Guid Identifier { get; init; }
}
