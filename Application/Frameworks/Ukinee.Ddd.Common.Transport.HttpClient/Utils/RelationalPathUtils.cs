using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Utils;

public static class EndpointsNames
{
    public static string Update<TEntity, TPayload>(string suffix)
    where TEntity : IEntity
    {
        return $"Update{typeof(TEntity).Name}Using{typeof(TPayload).Name}{suffix}";
    }

    public static string UpdateMany<TEntity, TPayload>(string suffix)
    where TEntity : IEntity
    {
        return $"UpdateMany{typeof(TEntity).Name}Using{typeof(TPayload).Name}{suffix}";
    }
}

public static class RelationalPathUtils
{
    public static string Find<TEntity>(string template)
    where TEntity : IEntity
    {
        return $"{typeof(TEntity).Name}/{template}";
    }

    public static string FindMany<TEntity>()
    where TEntity : IEntity
    {
        return $"{typeof(TEntity).Name}/find";
    }

    public static string FindAll<TEntity>()
    where TEntity : IEntity
    {
        return $"{typeof(TEntity).Name}";
    }

    public static string Create<TEntity, TPayload>()
    where TEntity : IEntity
    where TPayload : ITransportPayload
    {
        return $"{typeof(TEntity).Name}/create/{TPayload.RouteKey}";
    }

    public static string CreateMany<TEntity, TPayload>()
    where TEntity : IEntity
    where TPayload : ITransportPayload

    {
        return $"{typeof(TEntity).Name}/create-many/{TPayload.RouteKey}";
    }

    public static string EnsureExists<TEntity, TPayload>(string template)
    where TEntity : IEntity
    where TPayload : ITransportPayload
    {
        return $"{typeof(TEntity).Name}/ensure-exists/{TPayload.RouteKey}/{template}";
    }

    public static string EnsureExistsMany<TEntity, TPayload>()
    where TEntity : IEntity
    where TPayload : ITransportPayload
    {
        return $"{typeof(TEntity).Name}/ensure-exists-many/{TPayload.RouteKey}";
    }

    public static string Update<TEntity, TPayload>(string template)
    where TEntity : IEntity
    where TPayload : ITransportPayload
    {
        return $"{typeof(TEntity).Name}/update/{TPayload.RouteKey}/{template}";
    }

    public static string UpdateMany<TEntity, TPayload>()
    where TEntity : IEntity
    where TPayload : ITransportPayload
    {
        return $"{typeof(TEntity).Name}/update-many/{TPayload.RouteKey}";
    }

    public static string Delete<TEntity>(string template)
    where TEntity : IEntity
    {
        return $"{typeof(TEntity).Name}/{template}";
    }

    public static string DeleteMany<TEntity>()
    where TEntity : IEntity
    {
        return $"{typeof(TEntity).Name}/delete-many";
    }

    public static string TombstoneSync<TEntity>(string template)
    where TEntity : class, IEntity
    {
        return $"{typeof(TEntity).Name}/replicate/{template}";
    }

    public static string Sync<TEntity>(string template)
    where TEntity : IEntity
    {
        return $"{typeof(TEntity).Name}/sync/{template}";
    }
}
