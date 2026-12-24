using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Events
{
    public class EventWithOwnersDto : EventDto, IProjectable<Event, EventWithOwnersDto>
    {
        public UserSummaryDto? User { get; set; }
        public SpaceSummaryDto? Space { get; set; }

        public static new Expression<Func<Event, EventWithOwnersDto>> Projection =>
            @event => new EventWithOwnersDto
            {
                Id = @event.Id,
                Handle = @event.Handle,
                Title = @event.Title,
                Body = @event.Body,
                Status = @event.Status,
                Visibility = @event.Visibility,
                PublishedAtUtc = @event.PublishedAtUtc,
                StartsAtUtc = @event.StartsAtUtc,
                EndsAtUtc = @event.EndsAtUtc,
                RecurrenceRule = @event.RecurrenceRule,
                User = @event.User != null
                    ? new UserSummaryDto
                    {
                        Id = @event.User.Id,
                        Handle = @event.User.Handle,
                        Name = @event.User.Name,
                        Visibility = @event.User.Visibility,
                        IconImage = @event.User.Images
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
                Space = @event.Space != null
                    ? new SpaceSummaryDto
                    {
                        Id = @event.Space.Id,
                        Handle = @event.Space.Handle,
                        Name = @event.Space.Name,
                        Visibility = @event.Space.Visibility,
                        IconImage = @event.Space.Images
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

        public static new Expression<Func<Event, EventWithOwnersDto>> ProjectionWithRelationships =>
            @event => new EventWithOwnersDto
            {
                Id = @event.Id,
                Handle = @event.Handle,
                Title = @event.Title,
                Body = @event.Body,
                Status = @event.Status,
                Visibility = @event.Visibility,
                PublishedAtUtc = @event.PublishedAtUtc,
                StartsAtUtc = @event.StartsAtUtc,
                EndsAtUtc = @event.EndsAtUtc,
                RecurrenceRule = @event.RecurrenceRule,
                User = @event.User != null
                    ? new UserSummaryDto
                    {
                        Id = @event.User.Id,
                        Handle = @event.User.Handle,
                        Name = @event.User.Name,
                        Visibility = @event.User.Visibility,
                        IconImage = @event.User.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        ReceivedUserRelationships = @event.User.ReceivedUserRelationships
                           .Select(userUserRelationship => new UserUserRelationshipSummaryDto
                           {
                               Label = userUserRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                Space = @event.Space != null
                    ? new SpaceSummaryDto
                    {
                        Id = @event.Space.Id,
                        Handle = @event.Space.Handle,
                        Name = @event.Space.Name,
                        Visibility = @event.Space.Visibility,
                        IconImage = @event.Space.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        UserRelationships = @event.Space.UserRelationships
                           .Select(userSpaceRelationship => new UserSpaceRelationshipSummaryDto
                           {
                               Label = userSpaceRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                UserRelationships = @event.UserRelationships
                    .Select(userContentRelationship => new UserContentRelationshipSummaryDto
                    {
                        Label = userContentRelationship.Label
                    })
                    .ToList()
            };
    }
}
