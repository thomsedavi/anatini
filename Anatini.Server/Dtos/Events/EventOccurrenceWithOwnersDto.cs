using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Events
{
    public class EventOccurrenceWithOwnersDto : EventOccurrenceDto, IProjectable<EventOccurrence, EventOccurrenceWithOwnersDto>
    {
        public UserSummaryDto? User { get; set; }
        public SpaceSummaryDto? Space { get; set; }

        public static new Expression<Func<EventOccurrence, EventOccurrenceWithOwnersDto>> Projection =>
            eventOccurrence => new EventOccurrenceWithOwnersDto
            {
                Id = eventOccurrence.Id,
                Handle = eventOccurrence.Handle,
                Title = eventOccurrence.Title,
                Body = eventOccurrence.Body,
                Status = eventOccurrence.Status,
                Visibility = eventOccurrence.Visibility,
                PublishedAtUtc = eventOccurrence.PublishedAtUtc,
                StartsAtUtc = eventOccurrence.StartsAtUtc,
                EndsAtUtc = eventOccurrence.EndsAtUtc,
                Event = eventOccurrence.Parent != null
                    ? new EventSummaryDto
                    {
                        Id = ((Event)eventOccurrence.Parent).Id,
                        Handle = ((Event)eventOccurrence.Parent).Handle,
                        RecurrenceRule = ((Event)eventOccurrence.Parent).RecurrenceRule
                    }
                    : null,
                User = eventOccurrence.User != null
                    ? new UserSummaryDto
                    {
                        Id = eventOccurrence.User.Id,
                        Handle = eventOccurrence.User.Handle,
                        Name = eventOccurrence.User.Name,
                        Visibility = eventOccurrence.User.Visibility,
                        IconImage = eventOccurrence.User.Images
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
                Space = eventOccurrence.Space != null
                    ? new SpaceSummaryDto
                    {
                        Id = eventOccurrence.Space.Id,
                        Handle = eventOccurrence.Space.Handle,
                        Name = eventOccurrence.Space.Name,
                        Visibility = eventOccurrence.Space.Visibility,
                        IconImage = eventOccurrence.Space.Images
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

        public static new Expression<Func<EventOccurrence, EventOccurrenceWithOwnersDto>> ProjectionWithRelationships =>
            eventOccurrence => new EventOccurrenceWithOwnersDto
            {
                Id = eventOccurrence.Id,
                Handle = eventOccurrence.Handle,
                Title = eventOccurrence.Title,
                Body = eventOccurrence.Body,
                Status = eventOccurrence.Status,
                Visibility = eventOccurrence.Visibility,
                PublishedAtUtc = eventOccurrence.PublishedAtUtc,
                StartsAtUtc = eventOccurrence.StartsAtUtc,
                EndsAtUtc = eventOccurrence.EndsAtUtc,
                Event = eventOccurrence.Parent != null
                    ? new EventSummaryDto
                    {
                        Id = ((Event)eventOccurrence.Parent).Id,
                        Handle = ((Event)eventOccurrence.Parent).Handle,
                        RecurrenceRule = ((Event)eventOccurrence.Parent).RecurrenceRule
                    }
                    : null,
                User = eventOccurrence.User != null
                    ? new UserSummaryDto
                    {
                        Id = eventOccurrence.User.Id,
                        Handle = eventOccurrence.User.Handle,
                        Name = eventOccurrence.User.Name,
                        Visibility = eventOccurrence.User.Visibility,
                        IconImage = eventOccurrence.User.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        ReceivedUserRelationships = eventOccurrence.User.ReceivedUserRelationships
                           .Select(userUserRelationship => new UserUserRelationshipSummaryDto
                           {
                               Label = userUserRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                Space = eventOccurrence.Space != null
                    ? new SpaceSummaryDto
                    {
                        Id = eventOccurrence.Space.Id,
                        Handle = eventOccurrence.Space.Handle,
                        Name = eventOccurrence.Space.Name,
                        Visibility = eventOccurrence.Space.Visibility,
                        IconImage = eventOccurrence.Space.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        UserRelationships = eventOccurrence.Space.UserRelationships
                           .Select(userSpaceRelationship => new UserSpaceRelationshipSummaryDto
                           {
                               Label = userSpaceRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                UserRelationships = eventOccurrence.UserRelationships
                    .Select(userContentRelationship => new UserContentRelationshipSummaryDto
                    {
                        Label = userContentRelationship.Label
                    })
                    .ToList()
            };
    }
}
