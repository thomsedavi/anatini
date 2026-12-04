using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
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
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc,
                UserRelationships = work.UserRelationships
                    .Select(u => new UserContentRelationshipDto
                    {
                        Label = u.Label
                    })
                    .ToList()
            };
    }
}
