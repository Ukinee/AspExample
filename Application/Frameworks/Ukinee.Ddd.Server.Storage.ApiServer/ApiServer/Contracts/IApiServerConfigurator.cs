using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Common.Entities;

namespace Ukinee.Ddd.Server.Storage.ApiServer.Contracts;

public interface IApiServerConfigurator<TTag, TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public void ConfigureGroup(ILogger logger, RouteGroupBuilder groupBuilder);
    public void ConfigureEndpoint(ILogger logger, ApiServerEndpointDefinition<TTag, TIdentifier, TEntity> endpointDefinition);
}
