using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Storage.ApiServer;

public enum EndpointType
{
    Read,
    Create,
    Update,
    Delete,
    CustomRequireDddFeature,
    CustomIgnoreDddFeature,
}

public class ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
    string key,
    string? dependencyRegistrationHint,
    EndpointType endpointType,
    string pattern,
    DeclarationPlace declarationPlace,
    Func<IEndpointRouteBuilder, RouteHandlerBuilder> endpoint
)
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public string Key { get; } = key;
    public string? DependencyRegistrationHint { get; } = dependencyRegistrationHint;
    public EndpointType EndpointType { get; } = endpointType;
    public string Pattern { get; } = pattern;
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public Func<IEndpointRouteBuilder, RouteHandlerBuilder> Endpoint { get; } = endpoint;
    public List<Action<RouteHandlerBuilder>> Configurations { get; } = [];
}

