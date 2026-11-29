using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.AspNetCore.Contracts;
using Ukinee.Ddd.Local.AspNetCore.Diagnostics;

namespace Ukinee.Ddd.Local.AspNetCore;

public interface IApiServerDefinition
{
    public void RegisterAction(ILogger logger, IEndpointRouteBuilder app);
}

public class ApiServerDefinition<TTag, TIdentifier, TEntity> : DslNode<DslNode>, IApiServerDefinition
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public string BaseRoute { get; }

    public string Tag => $"{typeof(TTag).Name}.{typeof(TEntity).Name}";
    
    public IEnumerable<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> Endpoints => Children.OfType<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>>();

    private Action<RouteGroupBuilder>? _groupConfiguration;

    public ApiServerDefinition(
        DeclarationPlace declarationPlace,
        string baseRoute
    ) : base(declarationPlace)
    {
        BaseRoute = baseRoute;
    }

    public void ConfigureGroup(Action<RouteGroupBuilder> config)
    {
        _groupConfiguration += config;
    }

    public void RegisterAction(ILogger logger, IEndpointRouteBuilder app)
    {
        var extensions = Nodes.OfType<IApiServerConfigurator<TTag, TIdentifier, TEntity>>().ToList();
        var group = app.MapGroup(BaseRoute).WithTags(Tag);

        foreach (var apiServerConfigurator in extensions)
        {
            apiServerConfigurator.ConfigureGroup(logger, group);
        }

        _groupConfiguration?.Invoke(group);

        foreach (var endpointDefinition in Children.OfType<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>>())
        {
            var endpoint = endpointDefinition.Endpoint.Invoke(group);

            foreach (var apiServerConfigurator in extensions)
                apiServerConfigurator.ConfigureEndpoint(logger, endpointDefinition);

            endpointDefinition.Configurations.ForEach(e => e.Invoke(endpoint));
        }
    }

    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        serviceCollection.AddSingleton<IApiServerDefinition>(this);
    }

    public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        if (Parent == null)
        {
            var diagnostic = new GeneralDiagnostic(DiagnosticSeverity.Error, this, "ApiServer node requires a parent");

            sink.Report(diagnostic);

            return;
        }

        var dddDefinition = Parent.Nodes.OfType<DddDefinition<TIdentifier, TEntity>>().FirstOrDefault();

        if (dddDefinition == null)
        {
            var diagnostic = new GeneralDiagnostic(
                DiagnosticSeverity.Error,
                this,
                $"ApiServer node requires {nameof(DddDefinition<,>)} as a sibling. Use .Ddd to register it"
            );

            sink.Report(diagnostic);

            return;
        }

        var duplicateEndpoints = Endpoints
            .GroupBy(e => (e.Key, e.Feature))
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .ToList();

        if (duplicateEndpoints.Count > 0)
        {
            var diagnostic = new DuplicateEndpointsDiagnostic<TTag, TIdentifier, TEntity>(this, duplicateEndpoints);

            sink.Report(diagnostic);
        }

        foreach (var apiServerFeatureDefinition in Children)
        {
            if (apiServerFeatureDefinition is ApiServerEndpointDefinition<TTag, TIdentifier, TEntity> endpoint)
                endpoint.Validate(dddDefinition, sink, registrationPolicy);
            else
                apiServerFeatureDefinition.Validate(sink, registrationPolicy);
        }
    }
}
