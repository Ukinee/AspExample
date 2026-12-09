using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.Storage.ApiServer.Contracts;
using Ukinee.Ddd.Server.Storage.ApiServer.Diagnostics;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Storage.ApiServer;

public interface IApiServerDefinition
{
    public void RegisterAction(ILogger logger, IEndpointRouteBuilder app);
}

public class ApiServerDefinition<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace, IEntityModuleNode parent, string baseRoute)
    :  IApiServerDefinition, IValidatorNode, IFeatureNode, IRegistererNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    private Action<RouteGroupBuilder>? _groupConfiguration;

    public string Tag => $"{typeof(TTag).Name}.{typeof(TEntity).Name}";
    public string BaseRoute { get; } = baseRoute;

    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public List<IExtensionNode> Extensions { get; } = [];
    public IEntityModuleNode Parent { get; } = parent;
    public List<IValidatorNode> Validators { get; } = [];
    public IEnumerable<string> RegisteredKeys => Endpoints.Select(e => e.Key);

    public List<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> Endpoints { get; } = [];

    public List<IApiServerConfigurator<TTag, TIdentifier, TEntity>> Configurators { get; } = [];

    public void ConfigureGroup(Action<RouteGroupBuilder> config)
    {
        _groupConfiguration += config;
    }

    public void RegisterAction(ILogger logger, IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(BaseRoute).WithTags(Tag);

        foreach (var apiServerConfigurator in Configurators)
        {
            apiServerConfigurator.ConfigureGroup(logger, group);
        }

        _groupConfiguration?.Invoke(group);

        foreach (var endpointDefinition in Endpoints)
        {
            var endpoint = endpointDefinition.Endpoint.Invoke(group);

            foreach (var apiServerConfigurator in Configurators)
                apiServerConfigurator.ConfigureEndpoint(logger, endpointDefinition);

            endpointDefinition.Configurations.ForEach(e => e.Invoke(endpoint));
        }
    }

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        serviceCollection.AddSingleton<IApiServerDefinition>(this);
    }

    public void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
    {
        var duplicateEndpoints = Endpoints
            .ToLookup(e => (e.Key, e.Pattern))
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .ToList();

        if (duplicateEndpoints.Count > 0)
        {
            var diagnostic = new DuplicateEndpointsDiagnostic<TTag, TIdentifier, TEntity>(this, duplicateEndpoints);

            sink.Report(diagnostic);
        }

        var dddDefinition = Parent.Features.OfType<DddDefinition<TIdentifier, TEntity>>().FirstOrDefault();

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

        var dddFeatures = dddDefinition.Features.ToDictionary(c => c.Key);

        var endpointsWithMissingDddFeatures = Endpoints
            .Where(endpoint => !dddFeatures.ContainsKey(endpoint.Key))
            .Where(endpoint => endpoint.EndpointType != EndpointType.CustomIgnoreDddFeature)
            .ToList();

        if (endpointsWithMissingDddFeatures.Count > 0)
        {
            sink.Report(new EndpointsWithMissingDddFeaturesDiagnostic<TTag, TIdentifier, TEntity>(dddDefinition, this, endpointsWithMissingDddFeatures));
        }
    }


    public IEnumerable<INode> Traverse()
    {
        foreach (var extension in Extensions)
            yield return extension;

        foreach (var validator in Validators)
            yield return validator;
    }
}
