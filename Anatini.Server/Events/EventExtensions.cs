using Anatini.Server.Contents;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Events;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Utils;

namespace Anatini.Server.Events
{
    public static class EventExtensions
    {
        public static async Task<EventResult> ToEventResultAsync(this EventDto @event, ProfileSummaryDto? eventProfileSummary = null)
        {
            if (@event is EventWithProfileDto eventWithProfile)
            {
                eventProfileSummary ??= eventWithProfile.Profile;
            }

            var (isBookmarked, isHidden, isLiked, isCollected, isEditable, _) = await ContentHelper.GetContentDetails(@event, eventProfileSummary);

            return new EventResult
            {
                Id = @event.Id,
                Handle = @event.Handle,
                StartsAtNz = @event.StartsAtUtc.ConvertUtcToNz(),
                EndsAtNz = @event.EndsAtUtc?.ConvertUtcToNz(),
                Title = @event.Title ?? throw new InvalidOperationException(),
                Body = @event.Body,
                Visibility = @event.Visibility.ToString(),
                Status = @event.Status.ToString(),
                IsBookmarked = isBookmarked,
                IsHidden = isHidden,
                IsLiked = isLiked,
                IsCollected = isCollected,
                IsEditable = isEditable,
                HasRecurrenceRule = @event.RecurrenceRule != null
            };
        }

        public static async Task<EventOccurrenceResult> ToEventOccurrenceResultAsync(this EventOccurrenceDto eventOccurrence, IBlobService? blobService = null, ProfileSummaryDto? eventOccurrenceProfileSummary = null)
        {
            var @event = eventOccurrence.Event ?? throw new InvalidOperationException();

            if (eventOccurrence is EventOccurrenceWithProfileDto eventOccurrenceWithProfile)
            {
                eventOccurrenceProfileSummary ??= eventOccurrenceWithProfile.Profile;
            }

            var (isBookmarked, isHidden, isLiked, isCollected, isEditable, profileSummary) = await ContentHelper.GetContentDetails(eventOccurrence, eventOccurrenceProfileSummary, blobService);

            return new EventOccurrenceResult
            {
                Id = eventOccurrence.Id,
                Event = new EventSummaryResult
                {
                    Id = @event.Id,
                    Handle = @event.Handle,
                    HasRecurrenceRule = @event.RecurrenceRule != null
                },
                Profile = profileSummary,
                Handle = eventOccurrence.Handle,
                StartsAtNz = eventOccurrence.StartsAtUtc.ConvertUtcToNz(),
                EndsAtNz = eventOccurrence.EndsAtUtc.ConvertUtcToNz(),
                Title = eventOccurrence.Title ?? throw new InvalidOperationException(),
                Body = eventOccurrence.Body,
                Visibility = eventOccurrence.Visibility.ToString(),
                Status = eventOccurrence.Status.ToString(),
                IsBookmarked = isBookmarked,
                IsHidden = isHidden,
                IsLiked = isLiked,
                IsCollected = isCollected,
                IsEditable = isEditable
            };
        }

        public static IQueryable<EventOccurrence> ApplyFilters(this IQueryable<EventOccurrence> eventOccurrencesQueryable, Guid? requesterAccountId = null, EventOccurrencesQuery? eventOccurrencesQuery = null, Guid? eventOccurrencesProfileId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (requesterAccountId.HasValue)
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Where(eventOccurrence => (eventOccurrence.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (eventOccurrencesQuery != null)
                {
                    eventOccurrencesQueryable = eventOccurrencesQueryable
                        .ApplyContentsFilters(requesterAccountId.Value, eventOccurrencesQuery, eventOccurrencesProfileId);
                }
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Where(eventOccurrence => eventOccurrence.Visibility == Visibility.Public)
                    .Where(eventOccurrence => eventOccurrence.Status == Status.Published)
                    .Where(eventOccurrence => !eventOccurrence.PublishedAtUtc.HasValue || eventOccurrence.PublishedAtUtc.Value < utcNow);
            }

            return eventOccurrencesQueryable;
        }

    }
}
