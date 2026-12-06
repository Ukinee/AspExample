namespace Ukinee.Ddd.Server.SignalR.Contracts;

public interface IAbortSignalRConnectionUseCase
{
    public Task Execute(string connectionId, CancellationToken cancellationToken);
}
