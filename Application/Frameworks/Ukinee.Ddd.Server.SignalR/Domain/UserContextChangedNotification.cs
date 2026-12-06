using MediatR;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.SignalR.Domain;

public record UserContextChangedNotification : INotification
{
    public required UserContext OldContext { get; init; }
    public required UserContext NewContext { get; init; }
}
