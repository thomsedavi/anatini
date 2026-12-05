using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Works
{
    public class WorkDto : ContentDto, IProjectable<Work, WorkDto>
    {
        public static Expression<Func<Work, WorkDto>> Projection =>
            work => new WorkDto
            {
                Id = work.Id,
                Handle = work.Handle,
                Title = work.Title,
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc
            };

        public static Expression<Func<Work, WorkDto>> ProjectionWithRelationships =>
            work => new WorkDto
            {
                Id = work.Id,
                Handle = work.Handle,
                Title = work.Title,
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc,
                UserRelationships = work.UserRelationships
                    .Select(userContentRelationship => new UserContentRelationshipSummaryDto
                    {
                        Label = userContentRelationship.Label
                    })
                    .ToList()
            };

        public static readonly Func<Work, WorkDto> CompiledMap = Projection.Compile();

        public static WorkDto FromEntity(Work work) => CompiledMap(work);
    }
}
