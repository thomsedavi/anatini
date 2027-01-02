using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Content;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Events
{
    public class EventOccurrenceDto : ContentDto, IProjectable<EventOccurrence, EventOccurrenceDto>
    {
        public required DateTime StartsAtUtc { get; set; }
        public required DateTime EndsAtUtc { get; set; }
        public EventSummaryDto? Event { get; set; }

        public static Expression<Func<EventOccurrence, EventOccurrenceDto>> Projection =>
            eventOccurrence => new EventOccurrenceDto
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
                Event = eventOccurrence.Parent != null
                    ? new EventSummaryDto
                    {
                        Id = ((Event)eventOccurrence.Parent).Id,
                        Handle = ((Event)eventOccurrence.Parent).Handle,
                        RecurrenceRule = ((Event)eventOccurrence.Parent).RecurrenceRule
                    }
                    : null
            };

        public static Expression<Func<EventOccurrence, EventOccurrenceDto>> ProjectionWithRelationships(Guid _, Guid sourceProfileId) =>
            eventOccurrence => new EventOccurrenceDto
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
                Event = eventOccurrence.Parent != null
                    ? new EventSummaryDto
                    {
                        Id = ((Event)eventOccurrence.Parent).Id,
                        Handle = ((Event)eventOccurrence.Parent).Handle,
                        RecurrenceRule = ((Event)eventOccurrence.Parent).RecurrenceRule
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
