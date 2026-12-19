using System.Diagnostics;
using System.Runtime.CompilerServices;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.Utils;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Ddd.Server.Synchronization.Contracts;
using Ukinee.Ddd.Server.Synchronization.Dsl;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Users.Domain.Models.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.ApiServer;

public static class ApiServerFeatureBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TResponse>(ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> builder)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddSynchronizationProviderForLeaves(
            int batchSize = 200,
            Action<RouteHandlerBuilder>? routeBuilder = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string? methodName = null
        )
        {
            Debug.Assert(nameof(AddSynchronizationProviderForLeaves) == DslConstants.Extensions.Synchronization.Server.AddSynchronizationProviderForLeaves);
            methodName ??= nameof(AddSynchronizationProviderForLeaves);
            var pattern = RelationalPathUtils.Sync<TEntity>(SyncCursor.Template);

            return builder.AddSync<TTag, TIdentifier, TEntity, TResponse, SimpleTombstone<TIdentifier, TEntity>>(
                pattern,
                batchSize,
                routeBuilder,
                filePath,
                lineNumber,
                methodName
            );
        }

        public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddReplicationSource(
            int batchSize = 200,
            Action<RouteHandlerBuilder>? routeBuilder = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string? methodName = null
        )
        {
            Debug.Assert(nameof(AddReplicationSource) == DslConstants.Extensions.Synchronization.Server.AddReplicationSource);
            
            methodName ??= nameof(AddReplicationSource);
            var pattern = RelationalPathUtils.TombstoneSync<TEntity>(SyncCursor.Template);

            return builder.AddSync<TTag, TIdentifier, TEntity, TResponse, Tombstone<TIdentifier, TEntity>>(
                pattern,
                batchSize,
                routeBuilder,
                filePath,
                lineNumber,
                methodName
            );
        }

        private ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddSync<TTombstone>(
            string pattern,
            int batchSize,
            Action<RouteHandlerBuilder>? routeBuilder,
            string filePath,
            int lineNumber,
            string methodName
        )
        where TTombstone : ITombstone<TIdentifier, TEntity>
        {
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Extensions.Synchronization.Server.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var feature = builder.Feature;

            var hint = DslConstants.Extensions.Synchronization.Server.Hints.MissingReplicationSource();

            var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
                DslConstants.Extensions.Versioning.VersioningFeature<TEntity, TTombstone>(),
                hint,
                EndpointType.CustomRequireDddFeature,
                pattern,
                declarationContext,
                group =>
                {
                    var endpoint = group
                        .MapGet(
                            pattern,
                            async (
                                [FromRoute] long version,
                                [FromQuery] int? entityCursor,
                                [FromQuery] int? tombstoneCursor,
                                [FromServices] ISyncDataReader<TIdentifier, TEntity, TTombstone> reader,
                                [FromServices] IMapper mapper,
                                [FromServices] IUserContextProvider userContextProvider,
                                CancellationToken ct
                            ) =>
                            {
                                var cursor = new SyncCursor(version, entityCursor ?? SyncCursor.Start, tombstoneCursor ?? SyncCursor.Start);
                                var userContext = userContextProvider.GetActiveUserContext();

                                var page = await reader.ReadPage(userContext, cursor, batchSize, ct);

                                var result = mapper.Map<SyncResponse<TTombstone, TResponse>>(page);

                                return (IResult)TypedResults.Ok(result);
                            }
                        )
                        .WithName($"Sync{typeof(TEntity).Name}With{typeof(TTombstone).Name}v{builder.Feature.Suffix}");

                    return endpoint;
                }
            );
            
            var syncConsumer = new ServerSynchronizationSotConsumer(declarationContext, endpointDefinition);
            feature.Extensions.Add(syncConsumer);
            SyncServerConsistencyValidator<TTag, TIdentifier, TEntity>.TryAdd(feature.Parent, declarationContext);

            if (routeBuilder != null)
                endpointDefinition.Configurations.Add(routeBuilder);

            feature.Endpoints.Add(endpointDefinition);

            return builder;
        }
    }
}
