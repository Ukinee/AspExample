using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.SignalR.Domain;

public record UserContextChangedNotification : IDomainEvent
{
    public required UserContext OldContext { get; init; }
    public required UserContext NewContext { get; init; }
}
