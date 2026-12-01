using System.Runtime.CompilerServices;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Extensions.Replication.Dsl;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.Utils;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Users.Domain.Contracts;

namespace Ukinee.Ddd.Extensions.Replication.AspNetCore;

public static class ApiServerFeatureBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TResponse>(ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> builder)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        public ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse> AddVersionedSync(
            int batchSize = 200,
            Action<RouteHandlerBuilder>? routeBuilder = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string? methodName = null
        )
        {
            methodName ??= nameof(AddVersionedSync);   
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var pattern = RelationalPathUtils.Sync<TEntity>(SyncCursor.Template);

            var feature = builder.Feature;

            var endpointDefinition = new ApiServerEndpointDefinition<TTag, TIdentifier, TEntity>(
                ReplicationConstants.ReplicationFeature<TEntity>(),
                EndpointType.Custom,
                pattern,
                declarationPlace,
                group =>
                {
                    var endpoint = group
                        .MapGet(
                            pattern,
                            async (
                                [FromRoute] long fromVersion,
                                [FromServices] ISyncDataReader<TIdentifier, TEntity> reader,
                                [FromServices] IMapper mapper,
                                [FromServices] IUserContextProvider userContextProvider,
                                CancellationToken ct
                            ) =>
                            {
                                var userContext = userContextProvider.GetActiveUserContext();

                                throw new NotImplementedException();

                                // var result = await reader.Execute(userContext);

                                // return (IResult)TypedResults.Ok(response);
                            }
                        )
                        .WithName($"Sync{typeof(TEntity).Name}");

                    return endpoint;
                }
            );

            if (routeBuilder != null)
                endpointDefinition.Configurations.Add(routeBuilder);

            feature.Add(endpointDefinition);

            return builder;
        }
    }
}
