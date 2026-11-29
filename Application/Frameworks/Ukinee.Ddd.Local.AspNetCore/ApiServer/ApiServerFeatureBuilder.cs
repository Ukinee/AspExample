using System.Runtime.CompilerServices;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.Utils;
using Ukinee.Users.Domain.Contracts;

namespace Ukinee.Ddd.Local.AspNetCore;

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
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        return WithFindMany(builder, filePath, lineNumber)
            .WithGet(builder, filePath, lineNumber)
            .WithGetAll(builder, filePath, lineNumber);
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterDelete(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        return WithDelete(builder, filePath, lineNumber)
            .WithDeleteRange(builder, filePath, lineNumber);
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterCrud<TCreatePayload, TUpdatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        return RegisterRead(builder, filePath, lineNumber)
                .RegisterDelete(builder, filePath, lineNumber)
                .RegisterCreate<TCreatePayload>(builder, filePath, lineNumber)
                .RegisterUpdate<TUpdatePayload>(builder, filePath, lineNumber)
            ;
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterCrud<TPayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        return RegisterRead(builder, filePath, lineNumber)
                .RegisterDelete(builder, filePath, lineNumber)
                .RegisterCreate<TPayload>(builder, filePath, lineNumber)
                .RegisterUpdate<TPayload>(builder, filePath, lineNumber)
            ;
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterUpdate<TPayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        return AddUpdate<TPayload>(builder, filePath, lineNumber)
            .AddUpdateMany<TPayload>(builder, filePath, lineNumber);
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> RegisterCreate<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        return WithThrowingOnDuplicatesCreateMany<TCreatePayload>(builder, filePath, lineNumber)
            .WithThrowingOnDuplicatesCreate<TCreatePayload>(builder, filePath, lineNumber);
    }

    public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddGroupConfiguration(
        Action<RouteGroupBuilder> builder
    )
    {
        Feature.ConfigureGroup(builder);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithGetAll(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.Reader,
            DddConstants.Reader,
            nameof(WithGetAll),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapGet(
                        RelationalPathUtils.FindAll<TEntity>(),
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
                    .WithName($"GetAll{typeof(TEntity).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithFindMany(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.Reader,
            DddConstants.Reader,
            nameof(WithFindMany),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        RelationalPathUtils.FindMany<TEntity>(),
                        (
                            [FromBody] SearchByIdRequest<TIdentifier> request,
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
                    .WithName($"FindMany{typeof(TEntity).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithGet(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.Reader,
            DddConstants.Reader,
            nameof(WithGet),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapGet(
                        RelationalPathUtils.Find<TEntity>(TIdentifier.RouteTemplate),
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
                    .WithName($"GetSpecific{typeof(TEntity).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddUpdate<TUpdatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.PayloadEntityUpdaters,
            DddConstants.PayloadUpdateFeature<TUpdatePayload>(),
            nameof(AddUpdate),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapPut(
                        RelationalPathUtils.Update<TEntity, TUpdatePayload>(TIdentifier.RouteTemplate),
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
                    .WithName(EndpointsNames.Update<TEntity, TUpdatePayload>());

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddUpdateMany<TUpdatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.PayloadEntityUpdaters,
            DddConstants.PayloadUpdateFeature<TUpdatePayload>(),
            nameof(AddUpdateMany),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapPut(
                        RelationalPathUtils.UpdateMany<TEntity, TUpdatePayload>(),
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
                    .WithName(EndpointsNames.UpdateMany<TEntity, TUpdatePayload>());

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithThrowingOnDuplicatesCreate<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.EntityCreator,
            DddConstants.CreatorFeature<TCreatePayload>(),
            nameof(WithThrowingOnDuplicatesCreate),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        RelationalPathUtils.Create<TEntity, TCreatePayload>(),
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
                    .WithName($"Create{typeof(TEntity).Name}With{typeof(TCreatePayload).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithThrowingOnDuplicatesCreateMany<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.EntityCreator,
            DddConstants.CreatorFeature<TCreatePayload>(),
            nameof(WithThrowingOnDuplicatesCreateMany),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        RelationalPathUtils.CreateMany<TEntity, TCreatePayload>(),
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
                    .WithName($"CreateMany{typeof(TEntity).Name}With{typeof(TCreatePayload).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithEnsureExistsCreate<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.EnsureExists,
            DddConstants.EnsureExistsFeature<TCreatePayload>(),
            nameof(WithEnsureExistsCreate),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        RelationalPathUtils.EnsureExists<TEntity>(TIdentifier.RouteTemplate),
                        async (
                            [AsParameters] TIdentifier identifier,
                            [FromBody] TCreatePayload request,
                            [FromServices] IGetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload> useCase,
                            [FromServices] IMapper mapper,
                            [FromServices] IUserContextProvider userContextProvider,
                            CancellationToken ct
                        ) =>
                        {
                            var userContext = userContextProvider.GetActiveUserContext();

                            var entity = await useCase.Execute(userContext, identifier, request, ct);
                            var result = mapper.Map<TResponse>(entity);

                            return TypedResults.Created($"{Feature.BaseRoute}", result);
                        }
                    )
                    .WithName($"EnsureExists{typeof(TEntity).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithEnsureExistsCreateMany<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.EnsureExists,
            DddConstants.EnsureExistsFeature<TCreatePayload>(),
            nameof(WithEnsureExistsCreateMany),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapPost(
                        RelationalPathUtils.EnsureExistsMany<TEntity>(),
                        async (
                            [FromBody] IReadOnlyCollection<GetOrCreateRequest<TIdentifier, TCreatePayload>> requests,
                            [FromServices] IGetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload> useCase,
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
                    .WithName($"EnsureExistsMany{typeof(TEntity).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithDelete(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.EntityRemover,
            DddConstants.EntityRemover,
            nameof(WithDelete),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapDelete(
                        RelationalPathUtils.Delete<TEntity>(TIdentifier.RouteTemplate),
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
                    .WithName($"Delete{typeof(TEntity).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }

    public virtual ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> WithDeleteRange(
        Action<RouteHandlerBuilder>? builder = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
            DddConstants.EntityRemover,
            DddConstants.EntityRemover,
            nameof(WithDeleteRange),
            declarationPlace,
            group =>
            {
                var endpoint = group
                    .MapDelete(
                        RelationalPathUtils.DeleteMany<TEntity>(),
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
                    .WithName($"DeleteRange{typeof(TEntity).Name}");

                return endpoint;
            }
        );

        if (builder != null)
            endpointDefinition.Configurations.Add(builder);

        Feature.Add(endpointDefinition);

        return this;
    }
}
