using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Users.Domain.Models.Contracts;

namespace AspExample.Examples;

public class ExampleServerHub(IUserContextProvider userContextProvider, ISignalRConnectionStateStore connectionStateStore, HubSessionStore hubSessionStore)
    : HubBase(userContextProvider, connectionStateStore, hubSessionStore) { }

