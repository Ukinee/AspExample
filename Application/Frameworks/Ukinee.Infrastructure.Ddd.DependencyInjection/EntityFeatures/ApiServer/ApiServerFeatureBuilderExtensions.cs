using System.Net;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.External.Api.Domain;
using Ukinee.Infrastructure.Ddd.External.Api.Domain.ValueObjects;
using Ukinee.Infrastructure.Ddd.External.Api.GatewayServices;
using Ukinee.Infrastructure.Ddd.External.Api.Utils;
using Ukinee.Infrastructure.Ddd.External.Domain;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;
using Ukinee.Users.Domain.Contracts;

namespace Ukinee.Infrastructure.Ddd.DependencyInjection.EntityFeatures.ApiServer;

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
                                [FromServices] IVersionReader<TEntity> versionReader,
                                [FromServices] GetEntitiesSyncDataUseCase<TIdentifier, TEntity> useCase,
                                [FromServices] IMapper mapper,
                                [FromServices] IUserContextProvider userContextProvider,
                                CancellationToken ct
                            ) =>
                            {
                                var minAvailableVersion = await versionReader.GetMinAvailableVersionAsync(ct);

                                if (fromVersion < minAvailableVersion)
                                    return TypedResults.StatusCode((int)HttpStatusCode.Gone);

                                var userContext = userContextProvider.GetActiveUserContext();

                                var result = await useCase.Execute(userContext);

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
