using System.Diagnostics.CodeAnalysis;
using Ukinee.Ddd.Server.SignalR.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.SignalR.Contracts;

public interface ISignalRConnectionStateStore
{
    public SignalRConnectionState GetOrCreate(string connectionId, UserContext ctx);

    public bool TryGet(string connectionId, [NotNullWhen(true)] out SignalRConnectionState? state);
    public void Remove(string connectionId);

    public bool TryGet(Guid userContextGuid, out IReadOnlyCollection<SignalRConnectionState> state);
}
