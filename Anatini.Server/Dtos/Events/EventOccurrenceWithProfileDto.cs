using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Events
{
    public class EventOccurrenceWithProfileDto : EventOccurrenceDto, IProjectable<EventOccurrence, EventOccurrenceWithProfileDto>
    {
        public ProfileSummaryDto? Profile { get; set; }

        public static new Expression<Func<EventOccurrence, EventOccurrenceWithProfileDto>> Projection =>
            eventOccurrence => new EventOccurrenceWithProfileDto
            {
                Id = eventOccurrence.Id,
                ProfileId = eventOccurrence.ProfileId,
                Handle = eventOccurrence.Handle,
                Title = eventOccurrence.Title,
                Body = eventOccurrence.Body,
                Status = eventOccurrence.Status,
                Visibility = eventOccurrence.Visibility,
                PublishedAtUtc = eventOccurrence.PublishedAtUtc,
                StartsAtUtc = eventOccurrence.StartsAtUtc,
                EndsAtUtc = eventOccurrence.EndsAtUtc,
                Event = eventOccurrence.Event != null
                    ? new EventSummaryDto
                    {
                        Id = eventOccurrence.Event.Id,
                        Handle = eventOccurrence.Event.Handle,
                        RecurrenceRule = eventOccurrence.Event.RecurrenceRule
                    }
                    : null,
                Profile = eventOccurrence.Profile != null
                    ? new ProfileSummaryDto
                    {
                        Id = eventOccurrence.Profile.Id,
                        Type = eventOccurrence.Profile.Type,
                        Handle = eventOccurrence.Profile.Handle,
                        Name = eventOccurrence.Profile.Name,
                        Visibility = eventOccurrence.Profile.Visibility,
                        IconImage = eventOccurrence.Profile.Images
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

        public static new Expression<Func<EventOccurrence, EventOccurrenceWithProfileDto>> ProjectionWithRelationships(Guid sourceAccountId, Guid sourceProfileId) =>
            eventOccurrence => new EventOccurrenceWithProfileDto
            {
                Id = eventOccurrence.Id,
                ProfileId = eventOccurrence.ProfileId,
                Handle = eventOccurrence.Handle,
                Title = eventOccurrence.Title,
                Body = eventOccurrence.Body,
                Status = eventOccurrence.Status,
                Visibility = eventOccurrence.Visibility,
                PublishedAtUtc = eventOccurrence.PublishedAtUtc,
                StartsAtUtc = eventOccurrence.StartsAtUtc,
                EndsAtUtc = eventOccurrence.EndsAtUtc,
                Event = eventOccurrence.Event != null
                    ? new EventSummaryDto
                    {
                        Id = eventOccurrence.Event.Id,
                        Handle = eventOccurrence.Event.Handle,
                        RecurrenceRule = eventOccurrence.Event.RecurrenceRule
                    }
                    : null,
                Profile = eventOccurrence.Profile != null
                    ? new ProfileSummaryDto
                    {
                        Id = eventOccurrence.Profile.Id,
                        Type = eventOccurrence.Profile.Type,
                        Handle = eventOccurrence.Profile.Handle,
                        Name = eventOccurrence.Profile.Name,
                        Visibility = eventOccurrence.Profile.Visibility,
                        IconImage = eventOccurrence.Profile.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        ReceivedAccountRelationships = eventOccurrence.Profile.ReceivedAccountRelationships
                           .Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == sourceAccountId)
                           .Select(accountProfileRelationship => new AccountProfileRelationshipSummaryDto
                           {
                               Label = accountProfileRelationship.Label
                           })
                           .ToList(),
                        ReceivedProfileRelationships = eventOccurrence.Profile.ReceivedProfileRelationships
                           .Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == sourceProfileId)
                           .Select(profileProfileRelationship => new ProfileProfileRelationshipSummaryDto
                           {
                               Label = profileProfileRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                ReceivedProfileRelationships = eventOccurrence.ReceivedProfileRelationships
                    .Where(profileContentRelationship => profileContentRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileContentRelationship => new ProfileContentRelationshipSummaryDto
                    {
                        Label = profileContentRelationship.Label
                    })
                    .ToList()
            };
    }
}
