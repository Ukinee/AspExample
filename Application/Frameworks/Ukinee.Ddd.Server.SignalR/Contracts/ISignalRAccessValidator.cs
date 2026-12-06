using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.SignalR.Contracts;

public interface ISignalRAccessValidator<in TRequest>
{
    Task<bool> ValidateAccess(TRequest request, UserContext userContext);
}
