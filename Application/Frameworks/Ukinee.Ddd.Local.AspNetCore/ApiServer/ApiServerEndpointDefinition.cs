using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Local.AspNetCore;

public enum EndpointType
{
    Read,
    Create,
    Update,
    Delete,
    CustomRequireDddFeature,
    CustomIgnoreDddFeature,
}

public class ApiServerEndpointDefinition<TTag, TIdentifier, TEntity> : EmptyDslNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public ApiServerEndpointDefinition(
        string key,
        EndpointType endpointType,
        string pattern,
        DeclarationPlace declarationPlace,
        Func<IEndpointRouteBuilder, RouteHandlerBuilder> endpoint
    ) : base(declarationPlace)
    {
        Key = key;
        EndpointType = endpointType;
        Pattern = pattern;
        Endpoint = endpoint;
    }

    public string Key { get; }
    public EndpointType EndpointType { get; }
    public string Pattern { get; }

    public Func<IEndpointRouteBuilder, RouteHandlerBuilder> Endpoint { get; }
    public List<Action<RouteHandlerBuilder>> Configurations { get; } = [];

    public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        throw new InvalidOperationException("Must not be called");
    }

    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        throw new InvalidOperationException("Must not be called");
    }
}
