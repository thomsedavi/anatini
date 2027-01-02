using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Events
{
    public class EventWithProfileDto : EventDto, IProjectable<Event, EventWithProfileDto>
    {
        public ProfileSummaryDto? Profile { get; set; }

        public static new Expression<Func<Event, EventWithProfileDto>> Projection =>
            @event => new EventWithProfileDto
            {
                Id = @event.Id,
                ProfileId = @event.ProfileId,
                Handle = @event.Handle,
                Title = @event.Title,
                Body = @event.Body,
                Status = @event.Status,
                Visibility = @event.Visibility,
                PublishedAtUtc = @event.PublishedAtUtc,
                StartsAtUtc = @event.StartsAtUtc,
                EndsAtUtc = @event.EndsAtUtc,
                RecurrenceRule = @event.RecurrenceRule,
                Profile = @event.Profile != null
                    ? new ProfileSummaryDto
                    {
                        Id = @event.Profile.Id,
                        Type = @event.Profile.Type,
                        Handle = @event.Profile.Handle,
                        Name = @event.Profile.Name,
                        Visibility = @event.Profile.Visibility,
                        IconImage = @event.Profile.Images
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

        public static new Expression<Func<Event, EventWithProfileDto>> ProjectionWithRelationships(Guid sourceAccountId, Guid sourceProfileId) =>
            @event => new EventWithProfileDto
            {
                Id = @event.Id,
                ProfileId = @event.ProfileId,
                Handle = @event.Handle,
                Title = @event.Title,
                Body = @event.Body,
                Status = @event.Status,
                Visibility = @event.Visibility,
                PublishedAtUtc = @event.PublishedAtUtc,
                StartsAtUtc = @event.StartsAtUtc,
                EndsAtUtc = @event.EndsAtUtc,
                RecurrenceRule = @event.RecurrenceRule,
                Profile = @event.Profile != null
                    ? new ProfileSummaryDto
                    {
                        Id = @event.Profile.Id,
                        Type = @event.Profile.Type,
                        Handle = @event.Profile.Handle,
                        Name = @event.Profile.Name,
                        Visibility = @event.Profile.Visibility,
                        IconImage = @event.Profile.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        ReceivedAccountRelationships = @event.Profile.ReceivedAccountRelationships
                           .Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == sourceAccountId)
                           .Select(accountProfileRelationship => new AccountProfileRelationshipSummaryDto
                           {
                               Label = accountProfileRelationship.Label
                           })
                           .ToList(),
                        ReceivedProfileRelationships = @event.Profile.ReceivedProfileRelationships
                           .Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == sourceProfileId)
                           .Select(profileProfileRelationship => new ProfileProfileRelationshipSummaryDto
                           {
                               Label = profileProfileRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                ReceivedProfileRelationships = @event.ReceivedProfileRelationships
                    .Where(profileContentRelationship => profileContentRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileContentRelationship => new ProfileContentRelationshipSummaryDto
                    {
                        Label = profileContentRelationship.Label
                    })
                    .ToList()
            };
    }
}
