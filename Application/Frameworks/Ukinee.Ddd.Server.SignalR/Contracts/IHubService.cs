using Microsoft.AspNetCore.SignalR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.SignalR;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.SignalR.Contracts;

public interface IHubService<TIdentifier, TEntity, in TRequest>
where TRequest : ISignalRSubscribeRequest
where TEntity : IEntity<TIdentifier> 
{
    public Task Subscribe(Hub hub, UserContext userContext, TRequest request);
    public Task Unsubscribe(Hub hub, UserContext userContext, Guid requestGuid);
}
