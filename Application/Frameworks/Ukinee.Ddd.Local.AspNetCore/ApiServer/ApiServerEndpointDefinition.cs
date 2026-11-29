using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Local.AspNetCore;

public class ApiServerEndpointDefinition<TTag, TIdentifier, TEntity> : EmptyDslNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public ApiServerEndpointDefinition(
        string key,
        string dddKey,
        string feature,
        DeclarationPlace declarationPlace,
        Func<IEndpointRouteBuilder, RouteHandlerBuilder> endpoint
    ) : base(declarationPlace)
    {
        Key = key;
        Feature = feature;
        Endpoint = endpoint;
        DddKey = dddKey;
    }

    public string Key { get; }
    public string DddKey { get; }
    public string Feature { get; }

    public Func<IEndpointRouteBuilder, RouteHandlerBuilder> Endpoint { get; }
    public List<Action<RouteHandlerBuilder>> Configurations { get; } = [];

    public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        var ddd = Parent!.Parent!.Nodes.OfType<DddDefinition<TIdentifier, TEntity>>().FirstOrDefault()!;

        Validate(ddd, sink, registrationPolicy);
    }

    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        throw new InvalidOperationException("Must not be called");
    }

    public void Validate(
        DddDefinition<TIdentifier, TEntity> dddDefinition,
        IDiagnosticSink sink,
        RegistrationPolicy registrationPolicy
    )
    {
        throw new NotImplementedException();
    }
}
