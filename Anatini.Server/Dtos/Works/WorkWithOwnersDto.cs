using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Works
{
    public class WorkWithOwnersDto : WorkDto, IProjectable<Work, WorkWithOwnersDto>
    {
        public UserSummaryDto? User { get; set; }
        public SpaceSummaryDto? Space { get; set; }

        public static new Expression<Func<Work, WorkWithOwnersDto>> Projection =>
            work => new WorkWithOwnersDto
            {
                Id = work.Id,
                Handle = work.Handle,
                Title = work.Title,
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc,
                User = work.User != null
                    ? new UserSummaryDto
                    {
                        Id = work.User.Id,
                        Handle = work.User.Handle,
                        Name = work.User.Name,
                        Visibility = work.User.Visibility,
                        IconImage = work.User.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault()
                    }
                    : null,
                Space = work.Space != null
                    ? new SpaceSummaryDto
                    {
                        Id = work.Space.Id,
                        Handle = work.Space.Handle,
                        Name = work.Space.Name,
                        Visibility = work.Space.Visibility,
                        IconImage = work.Space.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault()
                    }
                    : null
            };

        public static new Expression<Func<Work, WorkWithOwnersDto>> ProjectionWithRelationships =>
            work => new WorkWithOwnersDto
            {
                Id = work.Id,
                Handle = work.Handle,
                Title = work.Title,
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc,
                User = work.User != null
                    ? new UserSummaryDto
                    {
                        Id = work.User.Id,
                        Handle = work.User.Handle,
                        Name = work.User.Name,
                        Visibility = work.User.Visibility,
                        IconImage = work.User.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        ReceivedUserRelationships = work.User.ReceivedUserRelationships
                           .Select(userUserRelationship => new UserUserRelationshipSummaryDto
                           {
                               Label = userUserRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                Space = work.Space != null
                    ? new SpaceSummaryDto
                    {
                        Id = work.Space.Id,
                        Handle = work.Space.Handle,
                        Name = work.Space.Name,
                        Visibility = work.Space.Visibility,
                        IconImage = work.Space.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        UserRelationships = work.Space.UserRelationships
                           .Select(userSpaceRelationship => new UserSpaceRelationshipSummaryDto
                           {
                               Label = userSpaceRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                UserRelationships = work.UserRelationships
                    .Select(userContentRelationship => new UserContentRelationshipSummaryDto
                    {
                        Label = userContentRelationship.Label
                    })
                    .ToList()
            };
    }
}
