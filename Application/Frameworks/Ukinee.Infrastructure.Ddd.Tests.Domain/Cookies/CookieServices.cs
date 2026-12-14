using FluentValidation;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Tests.Domain.Cookies;

public class CookieFactory : ICreateEntityFactory<CreateCookieRequest, Cookie>, IUpdateEntityFactory<UpdateCookieRequest, Cookie>
{
    public Cookie Create(UserContext userContext, CreateCookieRequest payload)
    {
        return new Cookie {
            Identifier = CookieIdentifier.Create(userContext, Guid.NewGuid().ToString()),
            Calories = payload.Calories,
            IsAvailableForPublicRead = true,
        };
    }

    public Cookie Update(UserContext userContext, Cookie old, UpdateCookieRequest payload)
    {
        return old with {
            Calories = payload.Calories,
        };
    }
}

public class CookieMapService : IMapService<CookieResponse, Cookie>
{
    public ValueTask<Cookie> Map(CookieResponse externalEntity, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            new Cookie {
                Identifier = externalEntity.Identifier,
                Calories = externalEntity.Calories,
                IsAvailableForPublicRead = externalEntity.IsAvailableForPublicRead,
            }
        );
    }

    public async ValueTask<IReadOnlyCollection<Cookie>> Map(IReadOnlyCollection<CookieResponse> externalEntities, CancellationToken cancellationToken)
    {
        var result = new List<Cookie>(externalEntities.Count);

        foreach (var externalEntity in externalEntities)
        {
            var entity = await Map(externalEntity, cancellationToken);

            result.Add(entity);
        }

        return result;
    }
}

public class CreateCookieRequestValidator : AbstractValidator<IEnumerable<CreateCookieRequest>>;
public class UpdateCookieRequestValidator : AbstractValidator<IEnumerable<UpdateCookieRequest>>;

public class CookieSignalRRequestRouteResolver : AccessTaggerRouteResolver<TestingTag, CookieIdentifier, Cookie, CookieSignalRRequest>
{
    public CookieSignalRRequestRouteResolver(IEntityAccessTagger<CookieIdentifier, Cookie> entityAccessPolicy) : base(entityAccessPolicy) { }
}

public class CookieSignalRAccessValidator : ISignalRAccessValidator<CookieSignalRRequest>
{
    public Task<bool> ValidateAccess(CookieSignalRRequest request, UserContext userContext)
    {
        throw new NotImplementedException();
    }
}
