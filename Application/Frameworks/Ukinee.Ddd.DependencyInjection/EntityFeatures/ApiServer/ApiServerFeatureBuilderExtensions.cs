using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Services;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.Utils;
using Ukinee.Users.Domain.Contracts;

namespace Ukinee.Ddd.DependencyInjection.EntityFeatures.ApiServer;

public static class ApiServerFeatureBuilderExtensions
{
    extension<TIdentifier, TEntity, TResponse>(ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> builder)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        public ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> AddVersionedSync(int batchSize = 200, Action<RouteHandlerBuilder>? routeBuilder = null)
        {
            return builder.AddCustomEndpoint((group, _) =>
                {
                    var endpoint = group
                        .MapGet(
                            RelationalPathUtils.Sync<TEntity>(SyncCursor.Template),
                            async (
                                [FromRoute] long fromVersion,
                                [FromServices] EfCoreSyncDataReader<TIdentifier, TEntity> reader,
                                [FromServices] IMapper mapper,
                                [FromServices] IUserContextProvider userContextProvider,
                                CancellationToken ct
                            ) =>
                            {
                                var userContext = userContextProvider.GetActiveUserContext();

                                var result = await reader.Execute(userContext);

                                return (IResult)TypedResults.Ok(response);
                            }
                        )
                        .WithName($"Sync{typeof(TEntity).Name}");

                    routeBuilder?.Invoke(endpoint);
                }
            );
        }
    }
}
