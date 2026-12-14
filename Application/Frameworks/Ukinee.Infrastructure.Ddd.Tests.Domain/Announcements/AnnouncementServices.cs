using FluentValidation;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;

public class AnnouncementFactory : ICreateEntityFactory<CreateAnnouncementRequest, Announcement>, IUpdateEntityFactory<UpdateAnnouncementContentsRequest, Announcement>
{
    public Announcement Create(UserContext userContext, CreateAnnouncementRequest payload)
    {
        return new Announcement {
            Identifier = AnnouncementIdentifier.Create(userContext, Guid.NewGuid()),
            IsAvailableForPublicRead = true,
            Contents = payload.Contents,
        };
    }

    public Announcement Update(UserContext userContext, Announcement old, UpdateAnnouncementContentsRequest payload)
    {
        return old with {
            Contents = payload.Contents,
        };
    }
}

public class AnnouncementMapService : IMapService<AnnouncementResponse, Announcement>
{
    public ValueTask<Announcement> Map(AnnouncementResponse externalEntity, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            new Announcement {
                Identifier = externalEntity.Identifier,
                IsAvailableForPublicRead = externalEntity.IsAvailableForPublicRead,
                Contents = externalEntity.Contents,
                GlobalVersion = externalEntity.GlobalVersion,
                Cursor = externalEntity.Cursor,
            }
        );
    }

    public async ValueTask<IReadOnlyCollection<Announcement>> Map(IReadOnlyCollection<AnnouncementResponse> externalEntities, CancellationToken cancellationToken)
    {
        var result = new List<Announcement>(externalEntities.Count);

        foreach (var externalEntity in externalEntities)
        {
            var entity = await Map(externalEntity, cancellationToken);

            result.Add(entity);
        }

        return result;
    }
}

public class CreateAnnouncementRequestValidator : AbstractValidator<IEnumerable<CreateAnnouncementRequest>> { }
public class UpdateAnnouncementContentsRequestValidator : AbstractValidator<IEnumerable<UpdateAnnouncementContentsRequest>> { }

public class AnnouncementSignalRRequestRouteResolver : AccessTaggerRouteResolver<TestingTag, AnnouncementIdentifier, Announcement, AnnouncementSignalRRequest>
{
    public AnnouncementSignalRRequestRouteResolver(IEntityAccessTagger<AnnouncementIdentifier, Announcement> entityAccessPolicy) : base(
        entityAccessPolicy
    ) { }
}

public class AnnouncementSignalRAccessValidator : ISignalRAccessValidator<AnnouncementSignalRRequest>
{
    public Task<bool> ValidateAccess(AnnouncementSignalRRequest request, UserContext userContext)
    {
        throw new NotImplementedException();
    }
}
