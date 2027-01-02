using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Content;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Events
{
    public class EventDto : ContentDto, IProjectable<Event, EventDto>
    {
        public required DateTime StartsAtUtc { get; set; }
        public DateTime? EndsAtUtc { get; set; }
        public string? RecurrenceRule { get; set; }

        public static Expression<Func<Event, EventDto>> Projection =>
            @event => new EventDto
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
                RecurrenceRule = @event.RecurrenceRule
            };

        public static Expression<Func<Event, EventDto>> ProjectionWithRelationships(Guid _, Guid sourceProfileId) =>
            @event => new EventDto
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
                ReceivedProfileRelationships = @event.ReceivedProfileRelationships
                    .Where(profileContentRelationship => profileContentRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileContentRelationship => new ProfileContentRelationshipSummaryDto
                    {
                        Label = profileContentRelationship.Label
                    })
                    .ToList()
            };

        public static readonly Func<Event, EventDto> CompiledMap = Projection.Compile();

        public static EventDto FromEntity(Event @event) => CompiledMap(@event);
    }
}
