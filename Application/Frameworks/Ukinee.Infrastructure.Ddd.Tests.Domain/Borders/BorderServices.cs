using FluentValidation;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Tests.Domain.Borders;

public class BorderFactory : ICreateEntityFactory<CreateBorderRequest, Border>, IUpdateEntityFactory<UpdateBorderRequest, Border>
{
    public Border Create(UserContext userContext, CreateBorderRequest payload)
    {
        return new Border {
            Identifier = BorderIdentifier.Create(Guid.NewGuid()),
            Size = payload.Size,
            IsAvailableForPublicRead = true,
        };
    }

    public Border Update(UserContext userContext, Border old, UpdateBorderRequest payload)
    {
        return old with {
            Size = payload.Size,
        };
    }
}

public class BorderMapService : IMapService<BorderResponse, Border>
{
    public ValueTask<Border> Map(BorderResponse externalEntity, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            new Border {
                Identifier = externalEntity.Identifier,
                IsAvailableForPublicRead = externalEntity.IsAvailableForPublicRead,
                Size = externalEntity.Size,
            }
        );
    }

    public async ValueTask<IReadOnlyCollection<Border>> Map(IReadOnlyCollection<BorderResponse> externalEntities, CancellationToken cancellationToken)
    {
        var result = new List<Border>(externalEntities.Count);

        foreach (var externalEntity in externalEntities)
        {
            var entity = await Map(externalEntity, cancellationToken);

            result.Add(entity);
        }

        return result;
    }
}


public class CreateBorderRequestValidator : AbstractValidator<IEnumerable<CreateBorderRequest>>;
public class UpdateBorderRequestValidator : AbstractValidator<IEnumerable<UpdateBorderRequest>>;
public class BorderSignalRRequestRouteResolver : AccessTaggerRouteResolver<TestingTag, BorderIdentifier, Border, BorderSignalRRequest>
{
    public BorderSignalRRequestRouteResolver(IEntityAccessTagger<BorderIdentifier, Border> entityAccessPolicy) : base(entityAccessPolicy) { }
}

public class BorderSignalRAccessValidator : ISignalRAccessValidator<BorderSignalRRequest>
{
    public Task<bool> ValidateAccess(BorderSignalRRequest request, UserContext userContext)
    {
        throw new NotImplementedException();
    }
}
