using Microsoft.AspNetCore.SignalR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.SignalR.Server.Contracts;

public interface IHubService<TIdentifier, TEntity, in TRequest>
where TRequest : ISignalRSubscribeRequest
where TEntity : IEntity<TIdentifier> 
{
    public Task Subscribe(Hub hub, UserContext userContext, TRequest request);
    public Task Unsubscribe(Hub hub, UserContext userContext, Guid requestGuid);
}
