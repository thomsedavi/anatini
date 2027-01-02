using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Content;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Works
{
    public class WorkDto : ContentDto, IProjectable<Work, WorkDto>
    {
        public static Expression<Func<Work, WorkDto>> Projection =>
            work => new WorkDto
            {
                Id = work.Id,
                ProfileId = work.ProfileId,
                Handle = work.Handle,
                Title = work.Title,
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc
            };

        public static Expression<Func<Work, WorkDto>> ProjectionWithRelationships(Guid _, Guid sourceProfileId) =>
            work => new WorkDto
            {
                Id = work.Id,
                ProfileId = work.ProfileId,
                Handle = work.Handle,
                Title = work.Title,
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc,
                ReceivedProfileRelationships = work.ReceivedProfileRelationships
                    .Where(profileContentRelationship => profileContentRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileContentRelationship => new ProfileContentRelationshipSummaryDto
                    {
                        Label = profileContentRelationship.Label
                    })
                    .ToList()
            };

        public static readonly Func<Work, WorkDto> CompiledMap = Projection.Compile();

        public static WorkDto FromEntity(Work work) => CompiledMap(work);
    }
}
