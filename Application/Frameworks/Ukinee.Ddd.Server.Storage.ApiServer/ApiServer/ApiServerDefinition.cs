using System.Text;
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
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Ddd.Server.Storage.ApiServer;

public interface IApiServerDefinition
{
    public void RegisterAction(ILogger logger, IEndpointRouteBuilder app);
}

public class ApiServerDefinition<TTag, TIdentifier, TEntity>(
    DeclarationContext declarationContext,
    string suffix,
    IEntityModuleNode parent,
    string baseRoute
) : IApiServerDefinition, IFeatureNode, IRegistererNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    private Action<RouteGroupBuilder>? _groupConfiguration;

    public string Tag => $"{typeof(TTag).Name}.{typeof(TEntity).Name}";
    public string BaseRoute { get; } = baseRoute;

    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public string Suffix { get; } = suffix;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.EntityModuleFeature;

    public IEntityModuleNode Parent { get; } = parent;

    public List<IExtensionNode> Extensions { get; } = [];
    public List<ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>> Endpoints { get; } = [];
    public List<IApiServerConfigurator<TTag, TIdentifier, TEntity>> Configurators { get; } = [];
    public IEnumerable<Type> RegisteringTypes { get; } = [typeof(IApiServerDefinition)];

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

    public void Accept(DslDiagnosticVisitor visitor)
    {
        var duplicateEndpoints = Endpoints
            .ToLookup(e => (e.Key, e.Pattern))
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .ToList();

        if (duplicateEndpoints.Count > 0)
        {
            var diagnostic = new DuplicateEndpointsDiagnostic<TTag, TIdentifier, TEntity>(this, duplicateEndpoints);

            visitor.Report(diagnostic);
        }

        var dddDefinition = Parent.FeatureNodes.OfType<DddDefinition<TIdentifier, TEntity>>().FirstOrDefault();

        if (dddDefinition == null)
        {
            var diagnostic = new MissingDddDefinitionSiblingForApiServer<TTag, TIdentifier, TEntity>(this);

            visitor.Report(diagnostic);

            return;
        }

        var dddFeatures = dddDefinition.Features.ToDictionary(c => c.Key);

        var endpointsWithMissingDddFeatures = Endpoints
            .Where(endpoint => !dddFeatures.ContainsKey(endpoint.Key))
            .Where(endpoint => endpoint.EndpointType != EndpointType.CustomIgnoreDddFeature)
            .ToList();

        if (endpointsWithMissingDddFeatures.Count > 0)
        {
            visitor.Report(new EndpointsWithMissingDddFeaturesDiagnostic<TTag, TIdentifier, TEntity>(dddDefinition, this, endpointsWithMissingDddFeatures));
        }

        visitor.Visit(Endpoints);
        visitor.Visit(Extensions);
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        visitor.AddEnumeration("Endpoints", Endpoints.OrderBy(e => e.EndpointType).ToList(), false);
        visitor.AddEnumeration("Extensions", Extensions, false);
    }

    public IEnumerable<INode> Traverse()
    {
        yield return this;

        foreach (var extension in Extensions)
            yield return extension;
    }
}
