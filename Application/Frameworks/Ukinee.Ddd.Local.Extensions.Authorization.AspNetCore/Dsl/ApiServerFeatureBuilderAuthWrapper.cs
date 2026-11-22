using Microsoft.AspNetCore.Builder;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;

namespace Ukinee.Ddd.Local.Extensions.Authorization.AspNetCore.Dsl;

public class ApiServerFeatureBuilderAuthWrapper<TIdentifier, TEntity, TResponse> : ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
{
    private readonly AuthorizationPolicyDefinition<TIdentifier, TEntity> _policyDefinition;

    public ApiServerFeatureBuilderAuthWrapper(
        ApiServerDefinition feature,
        AuthorizationPolicyDefinition<TIdentifier, TEntity> policyDefinition
    ) : base(feature)
    {
        _policyDefinition = policyDefinition;
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithGetAll(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Read);
        };

        return base.WithGetAll(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithFindMany(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Read);
        };

        return base.WithFindMany(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithGet(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Read);
        };

        return base.WithGet(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> AddUpdate<TUpdatePayload>(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Update);
        };

        return base.AddUpdate<TUpdatePayload>(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> AddUpdateMany<TUpdatePayload>(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Update);
        };

        return base.AddUpdateMany<TUpdatePayload>(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithThrowingOnDuplicatesCreate<TCreatePayload>(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Create);
        };

        return base.WithThrowingOnDuplicatesCreate<TCreatePayload>(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithThrowingOnDuplicatesCreateMany<TCreatePayload>(
        Action<RouteHandlerBuilder>? builder = null
    )
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Create);
        };

        return base.WithThrowingOnDuplicatesCreateMany<TCreatePayload>(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithEnsureExistsCreate<TCreatePayload>(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Create);
        };

        return base.WithEnsureExistsCreate<TCreatePayload>(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithEnsureExistsCreateMany<TCreatePayload>(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Create);
        };

        return base.WithEnsureExistsCreateMany<TCreatePayload>(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithDelete(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Delete);
        };

        return base.WithDelete(builder);
    }

    public override ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse> WithDeleteRange(Action<RouteHandlerBuilder>? builder = null)
    {
        builder += handlerBuilder =>
        {
            ApiAuthorizationHelper.ApplyPolicy(handlerBuilder, _policyDefinition, AuthorizedOperation.Delete);
        };

        return base.WithDeleteRange(builder);
    }
}
