using System.Runtime.CompilerServices;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.Utils;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Users.Domain.Models.Contracts;

namespace Ukinee.Ddd.Server.Storage.ApiServer;

public class ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
{
    public ApiServerFeatureBuilder(ApiServerDefinition<TTag, TIdentifier, TEntity> feature)
    {
        Feature = feature;
    }

    public ApiServerDefinition<TTag, TIdentifier, TEntity> Feature { get; }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterRead(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(RegisterRead);

        return WithFindMany(builder, methodName, filePath, lineNumber)
            .WithGet(builder, methodName, filePath, lineNumber)
            .WithGetAll(builder, methodName, filePath, lineNumber);
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterDelete(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(RegisterDelete);

        return WithDelete(builder, methodName, filePath, lineNumber)
            .WithDeleteRange(builder, methodName, filePath, lineNumber);
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterCrud<TCreatePayload, TUpdatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TUpdatePayload : ITransportPayload
    where TCreatePayload : ITransportPayload
    {
        methodName ??= nameof(RegisterCrud);

        return RegisterRead(builder, methodName, filePath, lineNumber)
                .RegisterDelete(builder, methodName, filePath, lineNumber)
                .RegisterCreate<TCreatePayload>(builder, methodName, filePath, lineNumber)
                .RegisterUpdate<TUpdatePayload>(builder, methodName, filePath, lineNumber)
            ;
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterCrud<TPayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TPayload : ITransportPayload
    {
        methodName ??= nameof(RegisterCrud);

        return RegisterRead(builder, methodName, filePath, lineNumber)
                .RegisterDelete(builder, methodName, filePath, lineNumber)
                .RegisterCreate<TPayload>(builder, methodName, filePath, lineNumber)
                .RegisterUpdate<TPayload>(builder, methodName, filePath, lineNumber)
            ;
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterUpdate<TPayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TPayload : ITransportPayload
    {
        methodName ??= nameof(RegisterUpdate);

        return AddUpdate<TPayload>(builder, methodName, filePath, lineNumber)
            .AddUpdateMany<TPayload>(builder, methodName, filePath, lineNumber);
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterCreate<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TCreatePayload : ITransportPayload
    {
        methodName ??= nameof(RegisterCreate);

        return WithThrowingOnDuplicatesCreateMany<TCreatePayload>(builder, methodName, filePath, lineNumber)
            .WithThrowingOnDuplicatesCreate<TCreatePayload>(builder, methodName, filePath, lineNumber);
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddGroupConfiguration(Action<RouteGroupBuilder> builder)
    {
        Feature.ConfigureGroup(builder);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithGetAll(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(WithGetAll);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.FindAll<TEntity>();

        var hint = DslConstants.Core.Storage.Hints.Read();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.Reader,
            hint,
            EndpointType.Read,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapGet(
                        pattern,
                        (
                            [FromServices] IGetAllEntityUseCase<TIdentifier, TEntity> useCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var found = useCase.ExecuteAll(userContext, ct);

                            return TypedResults.Ok(found.Select(mapper.Map<TResponse>));
                        }
                    )
                    .WithName($"GetAll{typeof(TEntity).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithFindMany(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(WithFindMany);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.FindMany<TEntity>();

        var hint = DslConstants.Core.Storage.Hints.Read();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.Reader,
            hint,
            EndpointType.Read,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        pattern,
                        (
                            [FromBody] SearchByIdsRequest<TIdentifier> request,
                            [FromServices] IGetEntityUseCase<TIdentifier, TEntity> useCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var result = useCase.ExecuteSoft(userContext, request.Identifiers, ct).Select(mapper.Map<TResponse>);

                            return TypedResults.Ok(result);
                        }
                    )
                    .WithName($"FindMany{typeof(TEntity).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithGet(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(WithGet);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.Find<TEntity>(TIdentifier.RouteTemplate);

        var hint = DslConstants.Core.Storage.Hints.Read();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.Reader,
            hint,
            EndpointType.Read,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapGet(
                        pattern,
                        async (
                            [AsParameters] TIdentifier identifier,
                            [FromServices] IGetEntityUseCase<TIdentifier, TEntity> useCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();
                            var entity = await useCase.Execute(userContext, identifier, ct);
                            var result = mapper.Map<TResponse>(entity);

                            return TypedResults.Ok(result);
                        }
                    )
                    .WithName($"GetSpecific{typeof(TEntity).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddUpdate<TUpdatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TUpdatePayload : ITransportPayload
    {
        methodName ??= nameof(AddUpdate);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var routePattern = RelationalPathUtils.Update<TEntity, TUpdatePayload>(TIdentifier.RouteTemplate);
        var missingFeatureHint = DslConstants.Core.Storage.Hints.PayloadUpdateFeature<TUpdatePayload>();
        var featureKey = DslConstants.Core.Storage.Ddd.PayloadUpdateFeature<TUpdatePayload>();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            featureKey,
            missingFeatureHint,
            EndpointType.Update,
            routePattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapPut(
                        routePattern,
                        async (
                            [AsParameters] TIdentifier identifier,
                            [FromBody] TUpdatePayload request,
                            [FromServices] IUpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload> updateUseCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var updatedEntity = await updateUseCase.Execute(userContext, identifier, request, ct);
                            var result = mapper.Map<TResponse>(updatedEntity);

                            return TypedResults.Ok(result);
                        }
                    )
                    .WithName(EndpointsNames.Update<TEntity, TUpdatePayload>(Feature.Suffix));

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddUpdateMany<TUpdatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TUpdatePayload : ITransportPayload
    {
        methodName ??= nameof(AddUpdateMany);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.UpdateMany<TEntity, TUpdatePayload>();

        var hint = DslConstants.Core.Storage.Hints.PayloadUpdateFeature<TUpdatePayload>();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.PayloadUpdateFeature<TUpdatePayload>(),
            hint,
            EndpointType.Update,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapPut(
                        pattern,
                        async (
                            [FromBody] IReadOnlyCollection<UpdateEntityRequest<TIdentifier, TUpdatePayload>> requests,
                            [FromServices] IUpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload> updateUseCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var updatedEntity = await updateUseCase.Execute(userContext, requests, ct);
                            var result = mapper.Map<TResponse>(updatedEntity);

                            return TypedResults.Ok(result);
                        }
                    )
                    .WithName(EndpointsNames.UpdateMany<TEntity, TUpdatePayload>(Feature.Suffix));

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithThrowingOnDuplicatesCreate<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TCreatePayload : ITransportPayload
    {
        methodName ??= nameof(WithThrowingOnDuplicatesCreate);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.Create<TEntity, TCreatePayload>();

        var hint = DslConstants.Core.Storage.Hints.CreatorFeature<TCreatePayload>();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.CreatorFeature<TCreatePayload>(),
            hint,
            EndpointType.Create,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        pattern,
                        async (
                            [FromBody] TCreatePayload request,
                            [FromServices] ICreateEntityUseCase<TEntity, TCreatePayload> useCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var entity = await useCase.Execute(userContext, request, ct);
                            var result = mapper.Map<TResponse>(entity);

                            return TypedResults.Created($"{Feature.BaseRoute}", result);
                        }
                    )
                    .WithName($"Create{typeof(TEntity).Name}With{typeof(TCreatePayload).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithThrowingOnDuplicatesCreateMany<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TCreatePayload : ITransportPayload
    {
        methodName ??= nameof(WithThrowingOnDuplicatesCreateMany);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.CreateMany<TEntity, TCreatePayload>();

        var hint = DslConstants.Core.Storage.Hints.CreatorFeature<TCreatePayload>();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.CreatorFeature<TCreatePayload>(),
            hint,
            EndpointType.Create,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        pattern,
                        async (
                            [FromBody] IReadOnlyCollection<TCreatePayload> requests,
                            [FromServices] ICreateEntityUseCase<TEntity, TCreatePayload> useCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var entity = await useCase.Execute(userContext, requests, ct);
                            var result = mapper.Map<List<TResponse>>(entity);

                            return TypedResults.Created($"{Feature.BaseRoute}", result);
                        }
                    )
                    .WithName($"CreateMany{typeof(TEntity).Name}With{typeof(TCreatePayload).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithEnsureExistsCreate<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TCreatePayload : ITransportPayload
    {
        methodName ??= nameof(WithEnsureExistsCreate);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.EnsureExists<TEntity, TCreatePayload>(TIdentifier.RouteTemplate);

        var hint = DslConstants.Core.Storage.Hints.EnsureExistsFeature<TCreatePayload>();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.EnsureExistsFeature<TCreatePayload>(),
            hint,
            EndpointType.Create,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        pattern,
                        async (
                            [FromBody] TCreatePayload request,
                            [FromServices] IEnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload> useCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var entity = await useCase.Execute(userContext, request, ct);
                            var result = mapper.Map<TResponse>(entity);

                            return TypedResults.Created($"{Feature.BaseRoute}", result);
                        }
                    )
                    .WithName($"EnsureExists{typeof(TEntity).Name}With{typeof(TCreatePayload).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithEnsureExistsCreateMany<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TCreatePayload : ITransportPayload
    {
        methodName ??= nameof(WithEnsureExistsCreateMany);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.EnsureExistsMany<TEntity, TCreatePayload>();

        var hint = DslConstants.Core.Storage.Hints.EnsureExistsFeature<TCreatePayload>();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.EnsureExistsFeature<TCreatePayload>(),
            hint,
            EndpointType.Create,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        pattern,
                        async (
                            [FromBody] IReadOnlyCollection<TCreatePayload> requests,
                            [FromServices] IEnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload> useCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var entity = await useCase.Execute(userContext, requests, ct);
                            var result = mapper.Map<List<TResponse>>(entity);

                            return TypedResults.Created($"{Feature.BaseRoute}", result);
                        }
                    )
                    .WithName($"EnsureExistsMany{typeof(TEntity).Name}With{typeof(TCreatePayload).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithDelete(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(WithDelete);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.Delete<TEntity>(TIdentifier.RouteTemplate);

        var hint = DslConstants.Core.Storage.Hints.Delete();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.EntityRemover,
            hint,
            EndpointType.Delete,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapDelete(
                        pattern,
                        async (
                            [AsParameters] TIdentifier identifier,
                            [FromServices] IRemoveEntityUseCase<TIdentifier, TEntity> removeUseCase,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            await removeUseCase.Execute(userContext, identifier, ct);

                            return TypedResults.NoContent();
                        }
                    )
                    .WithName($"Delete{typeof(TEntity).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithDeleteRange(
        Action<RouteHandlerBuilder>? builder = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(WithDeleteRange);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
        var pattern = RelationalPathUtils.DeleteMany<TEntity>();

        var hint = DslConstants.Core.Storage.Hints.Delete();

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DslConstants.Core.Storage.Ddd.EntityRemover,
            hint,
            EndpointType.Delete,
            pattern,
            declarationContext,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        pattern,
                        async (
                            [FromBody] List<TIdentifier> identifiers,
                            [FromServices] IRemoveEntityUseCase<TIdentifier, TEntity> removeUseCase,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            await removeUseCase.Execute(userContext, identifiers, ct);

                            return TypedResults.NoContent();
                        }
                    )
                    .WithName($"DeleteRange{typeof(TEntity).Name}{Feature.Suffix}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Endpoints.Add(endpointDefinition);

        return this;
    }
}
